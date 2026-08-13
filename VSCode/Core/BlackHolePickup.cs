using System.Collections.Generic;
using FortRise;
using Microsoft.Xna.Framework;
using Monocle;
using TowerFall;

namespace TFModFortRisePickupBlackHole
{
  public class BlackHolePickup : Pickup, IRegisterable
  {
    //private const float ATTRACTION_RADIUS = 60f;
    //private const float ATTRACTION_FORCE = 2.5f;
    //private const float TELEPORT_RADIUS = 5f;
    private Counter lifeCounter;
    //private Counter portal;
    private Vector2 position;
    private Sprite<int> sprite;
    //private Sprite<int> output;
    bool done = false;
    private Vector2 teleportPosition;
    private bool outputFound = false;
    private Dictionary<Entity, int> teleportImmunity = new Dictionary<Entity, int>();
    private const int IMMUNITY_FRAMES = 100;   // frames pendant lesquelles l'entité n'est pas attirée après tp

    public static IPickupEntry BlackHoleMeta = null!;

    public static void Register(IModContent content, IModRegistry registry)
    {
      // FortRise 5.2.3+ : PickupConfiguration exige une fabrique CreatePickup
      // (Func<CreatePickupArgs, Pickup>). Auparavant le registre instanciait
      // lui-meme le type via un constructeur (Vector2, Vector2) ; c'est desormais
      // au mod de construire le pickup, ce qui donne aussi acces au PlayerIndex.
      BlackHoleMeta = registry.Pickups.RegisterPickups("BlackHolePickup", new()
      {
        Name = "BlackHolePickup",
        // Une unite de masque vaut un milliieme, le taux le plus bas du jeu : c'est
        // ce qui permet au reglage de descendre sous 1 alors que l'API ne sait
        // ajouter que des entiers. Voir Rarity.
        Chance = Rarity.Unit,
        PickupType = typeof(BlackHolePickup),
        CreatePickup = args => new BlackHolePickup(args.Position, args.TargetPosition)
      });
    }

    public BlackHolePickup(Vector2 position, Vector2 targetPosition)
        : base(position, targetPosition)
    {
      this.position = position;
      base.Collider = new WrapHitbox(TFModFortRisePickupBlackHoleModule.Settings.attractionRadius * 2, 
                                      TFModFortRisePickupBlackHoleModule.Settings.attractionRadius * 2, 
                                      -TFModFortRisePickupBlackHoleModule.Settings.attractionRadius, 
                                      -TFModFortRisePickupBlackHoleModule.Settings.attractionRadius);
      this.sprite = TFGame.SpriteData.GetSpriteInt("SpawnPortal");
      this.sprite.Play(0, false);
      this.sprite.CenterOrigin();
      base.Add(this.sprite);
      this.Tag(GameTags.PlayerCollectible);
      this.lifeCounter = new Counter();
      this.lifeCounter.Set(300);

    }
    public override void Update()
    {
      base.Update();

      if (teleportImmunity.Count > 0)
      {
        // On fait une copie des clés pour itérer en sécurité
        var keys = new List<Entity>(teleportImmunity.Keys);

        foreach (var key in keys)
        {
          if (!teleportImmunity.ContainsKey(key))
            continue; // l'entité a été supprimée entre-temps

          teleportImmunity[key]--;

          if (teleportImmunity[key] <= 0)
          {
            teleportImmunity.Remove(key); // ok car on itère sur une copie
          }
        }
      }


      if (!outputFound && !TFModFortRisePickupBlackHoleModule.Settings.random)
      {
        outputFound = true;
        Vector2 offset = Vector2.Zero;
        float width = 16f;
        float height = 24f;
        int attempts = 0;
        do
        {
          teleportPosition = FindSafePosition(width, height);
          // Ajuster la position en fonction de l'offset du collider
          Vector2 testPos = teleportPosition - offset;
          if (!IsSolidAt(testPos, width, height))
          {
            break;
          }
          attempts++;
        } while (attempts < 50);

        //teleportPosition = new Vector2(position.X + 20, position.Y - 20);

        // Create portal effects and teleport
        Sprite<int> destSprite = TFGame.SpriteData.GetSpriteInt("SpawnPortal");
        Entity destPortal = new Entity(teleportPosition);
        destPortal.Add(destSprite);
        destSprite.Play(0, false);
        Level.Add(destPortal);
      }

      if (this.Collidable)
      {
        this.sprite.Scale.X = 2f + 0.05f * this.sine.ValueOverTwo;
        this.sprite.Scale.Y = 2f + 0.05f * this.sine.Value;
      }
      this.sprite.Position = base.DrawOffset;
      // Attirer les joueurs et les flèches à proximité
      foreach (Entity entity in this.Level[GameTags.Player])
      {
        Player player = entity as Player;
        if (player != null)
        {
          AttractionEffect(player);
        }
      }

      // Attirer les flèches
      foreach (Entity entity in this.Level[GameTags.Arrow])
      {
        Arrow arrow = entity as Arrow;
        if (arrow != null && arrow.State != Arrow.ArrowStates.Stuck)
        {
          AttractionEffect(arrow);
        }
      }
    }

    private void AttractionEffect(Entity entity)
    {
      if (teleportImmunity.ContainsKey(entity)) return;

      Vector2 direction = this.Position - entity.Position;
      float distance = direction.Length();

      if (distance < TFModFortRisePickupBlackHoleModule.Settings.attractionRadius)
      {
        // Calculer la force d'attraction
        float force = (1 - (distance / TFModFortRisePickupBlackHoleModule.Settings.attractionRadius)) 
                      * TFModFortRisePickupBlackHoleModule.Settings.attractionForce;
        direction.Normalize();

        //float maxSpeed = 300f; 
        if (entity is Player)
        {
          Player player = entity as Player;
          player.Speed += direction * force * Engine.TimeMult;
          //float speedLength = player.Speed.Length();
          //if (speedLength > maxSpeed)  //limit speed else game crash when teleport loop
          //{
          //  player.Speed = player.Speed / speedLength * maxSpeed;
          //}
        }
        else if (entity is Arrow)
        {
          Arrow arrow = entity as Arrow;
          arrow.Speed += direction * force * Engine.TimeMult;
          //float speedLength = arrow.Speed.Length();
          //if (speedLength > maxSpeed) //limit speed else game crash when teleport loop
          //{
          //  arrow.Speed = arrow.Speed / speedLength * maxSpeed;
          //}
        }

        // Téléporter si assez proche
        if (distance < TFModFortRisePickupBlackHoleModule.Settings.teleportRadius)
        {
          TeleportEntity(entity);
        }
      }
    }

    private Vector2 FindSafePosition(float width, float height)
    {
      const int MARGIN = 32;
      Vector2 pos;
      int attempts = 0;
      bool found = false;

      do
      {
        // Générer une position aléatoire avec une meilleure distribution
        pos = new Vector2(
            Calc.Random.Range(MARGIN, 320 - MARGIN),
            Calc.Random.Range(MARGIN, 240 - MARGIN)
        );

        // Vérifier si la position est sûre pour un joueur
        if (!IsSolidAt(pos, 16, 24))
        {
          found = true;
          break;
        }

        attempts++;
      } while (attempts < 50);

      // Si aucune position sûre n'est trouvée après 50 tentatives,
      // essayer de trouver une position plus en hauteur
      if (!found)
      {
        for (float y = MARGIN; y < 240 - MARGIN; y += 8)
        {
          for (float x = MARGIN; x < 320 - MARGIN; x += 8)
          {
            pos = new Vector2(x, y);
            if (!IsSolidAt(pos, width, height))
            {
              return pos;
            }
          }
        }
      }

      return pos;
    }

    private bool IsSolidAt(Vector2 position, float width, float height)
    {
      // Créer une hitbox temporaire pour tester les collisions
      WrapHitbox testHitbox = new WrapHitbox(width, height, -width / 2, -height / 2);  // Explicitement centrer la hitbox
      Entity testEntity = new Entity(position);
      testEntity.Collider = testHitbox;

      // Vérifier les collisions avec les solides
      foreach (Entity solid in base.Level[GameTags.Solid])
      {
        if (solid.Collider != null && testEntity.CollideCheck(solid))
        {

          return true;
        }
      }

      // Vérifier si la position est hors des limites du niveau
      if (position.X - width / 2 < 0 || position.X + width / 2 > 320 ||
          position.Y - height / 2 < 0 || position.Y + height / 2 > 240)
      {
        return true;
      }

      return false;
    }

    private void TeleportEntity(Entity entity)
    {
      //if (entity is Player player)
      //{
      //  player.Speed = Vector2.Zero;
      //}
      //else if (entity is Arrow arrow)
      //{
      //  arrow.Speed = Vector2.Zero;
      //}

      if (!TFModFortRisePickupBlackHoleModule.Settings.random) {
        // Teleport the entity
        entity.Position = teleportPosition;
        if (teleportImmunity.ContainsKey(entity))
        {
          teleportImmunity[entity] = IMMUNITY_FRAMES;
        }
        else
        {
          teleportImmunity.Add(entity, IMMUNITY_FRAMES);
        }
        return;
      }
      // Obtenir la taille exacte de l'entité et son offset de collider
      float width = 16f;
      float height = 24f;
      Vector2 offset = Vector2.Zero;

      if (entity.Collider != null)
      {
        width = entity.Collider.Width;
        height = entity.Collider.Height;
        if (entity.Collider is WrapHitbox hitbox)
        {
          offset = new Vector2(hitbox.Left, hitbox.Top);
        }
      }

      Vector2 newPos;
      int attempts = 0;
      bool found = false;

      do
      {
        newPos = FindSafePosition(width, height);
        // Ajuster la position en fonction de l'offset du collider
        Vector2 testPos = newPos - offset;
        if (!IsSolidAt(testPos, width, height))
        {
          found = true;
          break;
        }
        attempts++;
      } while (attempts < 50);

      if (!found)
      {
        newPos = entity.Position;
        return;
      }

      // Create portal effects and teleport
      Sprite<int> destSprite = TFGame.SpriteData.GetSpriteInt("SpawnPortal");
      Entity destPortal = new Entity(newPos);
      destPortal.Add(destSprite);
      destSprite.Play(0, false);
      Level.Add(destPortal);

      // Teleport the entity
      entity.Position = newPos;

      if (teleportImmunity.ContainsKey(entity)) {
        teleportImmunity[entity] = IMMUNITY_FRAMES;
      }
      else {
        teleportImmunity.Add(entity, IMMUNITY_FRAMES);
      }

      // Remove portals after animation
      destSprite.OnAnimationComplete = (Sprite<int> s) => {
        destPortal.RemoveSelf();
      };
    }

    public override void Render()
    {
      base.DrawGlow();
      this.sprite.DrawOutline(1);
      base.Render();
    }

    public override void TweenUpdate(float t)
    {
      base.TweenUpdate(t);
      this.sprite.Scale = Vector2.One * t;
    }

    private void DebugPrintLevelMap()
    {
      Logger.Info("=== LEVEL MAP ===");

      // Créer une hitbox de 1x1 pour tester chaque pixel
      WrapHitbox testHitbox = new WrapHitbox(1, 1);
      Entity testEntity = new Entity(Vector2.Zero);
      testEntity.Collider = testHitbox;

      for (int y = 0; y < 240; y++)
      {
        string line = "";
        for (int x = 0; x < 320; x++)
        {
          testEntity.Position = new Vector2(x, y);
          bool isSolid = false;

          foreach (Entity solid in base.Level[GameTags.Solid])
          {
            if (solid.Collider != null && testEntity.CollideCheck(solid))
            {
              isSolid = true;
              break;
            }
          }

          line += isSolid ? "1" : "0";
        }
        Logger.Info(line);
      }

      Logger.Info("=== END MAP ===");
    }
  }
}