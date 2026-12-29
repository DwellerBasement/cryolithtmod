using Cryolith.Content.Items.Placeables.Ore.Aero;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Cryolith.Content.Items.Weapons.Ranged.AeroSplice.AeroSplice;

// bow

namespace Cryolith.Content.Items.Weapons.Ranged.AeroSplice
{
    public class AeroSplice : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 11;
            Item.width = 12;
            Item.height = 28;
            Item.useAnimation = 25;
            Item.useTime = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.shootSpeed = 22f;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.useAmmo = AmmoID.Arrow;
            Item.DamageType = DamageClass.Ranged;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<Aerobar>(), 8);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}