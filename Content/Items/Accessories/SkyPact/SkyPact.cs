using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Cryolith.Content.Items.Accessories.AeolusCharm;
using Cryolith.Content.Items.Accessories.AccInferno;
using Cryolith.Content.Items.Accessories.AeroNecklace;

namespace Cryolith.Content.Items.Accessories.SkyPact
{
    internal class SkyPact : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 9);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.manaCost -= 0.09f;
            player.AddBuff(BuffID.Inferno, 2);
            player.statManaMax2 += 60;
            player.lifeRegen += 2;
            player.jumpSpeedBoost += 2.3f;
            player.GetDamage(DamageClass.Magic) += 0.05f;
            player.noFallDmg = true;
            player.runAcceleration *= 1.30f;
            player.GetJumpState(ExtraJump.BlizzardInABottle).Enable();
            
            player.GetModPlayer<AeroSpeedPlayer>().skyPactEquipped = true;

            if (player.statLife < player.statLifeMax2 * 0.25f)
            {
                player.GetDamage(DamageClass.Magic) += 0.10f;
                player.GetDamage(DamageClass.Generic) += 0.05f;
                player.lifeRegen += 6;
                player.runAcceleration *= 1.20f;
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofMight, 1);
            recipe.AddIngredient(ItemID.SoulofSight, 1);
            recipe.AddIngredient(ItemID.SoulofFright, 1);
            recipe.AddIngredient(ItemID.HallowedBar, 15);
            recipe.AddIngredient(ItemID.FrostCore, 1);
            recipe.AddIngredient(ItemID.AncientBattleArmorMaterial, 1);
            recipe.AddIngredient(ModContent.ItemType<AccInfernos>(), 1);
            recipe.AddIngredient(ModContent.ItemType<AeolusCharms>(), 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
