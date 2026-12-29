using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Cryolith.Content.Items.Placeables.Ore.Aero;

namespace Cryolith.Content.Items.Accessories.AeroNecklace
{
    internal class AeroNecklaces : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(gold: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.jumpSpeedBoost += 2.3f;
            player.runAcceleration *= 1.25f;
            player.GetModPlayer<AeroSpeedPlayer>().aeroNecklaceEquipped = true;

            if (player.statLife < player.statLifeMax2 * 0.2f)
            {
                player.lifeRegen += 9;
                player.moveSpeed += 0.03f;
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Feather, 3);
            recipe.AddIngredient(ItemID.Cloud, 20);
            recipe.AddIngredient(ModContent.ItemType<Aerobar>(), 7);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }

    public class AeroSpeedPlayer : ModPlayer
    {
        public bool aeroNecklaceEquipped;
        public bool skyPactEquipped;

        public override void ResetEffects()
        {
            aeroNecklaceEquipped = false;
            skyPactEquipped = false;
        }

        public override void PostUpdateRunSpeeds()
        {
            if (skyPactEquipped)
            {
                Player.accRunSpeed *= 1.14f;
                Player.maxRunSpeed *= 1.14f;

                if (Player.statLife < Player.statLifeMax2 * 0.25f)
                {
                    Player.maxRunSpeed *= 1.32f;
                }
            }
            else if (aeroNecklaceEquipped)
            {
                Player.accRunSpeed *= 1.10f;
                Player.maxRunSpeed *= 1.10f;
            }
        }
    }
}
