using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Cryolith.Content.Projectiles.CitrineStaffProj;
using Cryolith.Content.Items.Placeables.Ore.Citrine;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using System;

namespace Cryolith.Content.Items.Weapons.Magic.CitriniusStaff
{
    public class CitriniusStaff : ModItem
    {
        private const float AngularVarianceDegrees = 2f;
        private const float AngularJitterDegrees = 0.7f;

        // Alt-fire stats 
        private const int AltDamage = 48;
        private const int AltMana = 20;
        private const int AltUseTime = 40;   
        private const int AltUseAnimation = 30;

        public override void SetStaticDefaults()
        {
            // Tells the engine to point the sprite outward like a staff
            Item.staff[Item.type] = true; 
        }

        public override void SetDefaults()
        {
            // Establish Left-Click Defaults
            Item.damage = 11;
            Item.mana = 7;
            Item.DamageType = DamageClass.Magic;
            Item.width = 54;
            Item.height = 56;
            Item.useTime = 3;
            Item.useAnimation = 11;
            Item.reuseDelay = 14;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(0, 5, 0, 0);
            Item.rare = ItemRarityID.Yellow;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<CitrineStaffProj>();
            Item.shootSpeed = 12f;
            Item.noMelee = true;
            Item.channel = true;
            Item.UseSound = SoundID.Item43;
        }

        // Fixes the visual offset tracking
        public override Vector2? HoldoutOrigin()
        {
            // For Item.staff = true, (0,0) is the bottom-left corner of the asset.
            // X shifts the grip right. Y shifts the grip UP.
            // 6 pixels right, 6 pixels up targets the base handle of your 54x56 sprite.
            return new Vector2(6, 6);
        }

        // 1. Enable alternative right-click usage
        public override bool AltFunctionUse(Player player) => true;

        // 2. Change Use Time, Animation Speed, and AutoReuse depending on click type
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.useTime = AltUseTime;
                Item.useAnimation = AltUseAnimation;
                Item.UseSound = SoundID.Item71;
                Item.autoReuse = false; // Disable spamming for right-click
                Item.reuseDelay = 0;   // Remove primary fire's delay
            }
            else
            {
                // Reset back to primary defaults safely
                Item.useTime = 4;
                Item.useAnimation = 13;
                Item.UseSound = SoundID.Item43;
                Item.autoReuse = true;
                Item.reuseDelay = 14;
            }
            return base.CanUseItem(player);
        }

        // 3. Dynamic Damage Scaling
        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            if (player.altFunctionUse == 2)
            {
                damage.Base = AltDamage;
            }
        }

        // 4. Dynamic Mana Tuning
        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.altFunctionUse == 2)
            {
                mult *= (float)AltMana / 7f; 
            }

            if (player.statLife < player.statLifeMax2 / 4.5f)
            {
                mult *= 0.6f;
            }
        }

        // 5. Handling Projectiles & Accuracy
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                // Right-click: Straight shooting heavy projectile
                int altProjectile = ModContent.ProjectileType<CitrineStaffProj>(); 
                Projectile.NewProjectile(source, position, velocity, altProjectile, damage, knockback, player.whoAmI);
            }
            else
            {
                // Left-click: Fast primary fire with variance/jitter applied
                float totalVariance = AngularVarianceDegrees + AngularJitterDegrees;
                float spreadRadians = MathHelper.ToRadians(totalVariance);
                
                // Rotates the velocity vector slightly by a random value within your limits
                Vector2 perturbedVelocity = velocity.RotatedBy(Main.rand.NextFloat(-spreadRadians, spreadRadians));
                
                Projectile.NewProjectile(source, position, perturbedVelocity, type, damage, knockback, player.whoAmI);
            }

            return false; // Prevent Terraria from auto-firing an extra projectile
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Ruby, 5);
            recipe.AddIngredient(ItemID.HellstoneBar, 10);
            recipe.AddIngredient(ModContent.ItemType<Citrinebar>(), 20);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
