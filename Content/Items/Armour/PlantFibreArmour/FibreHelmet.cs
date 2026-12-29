using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Creative;
using Cryolith.Content.Items.Materials.PlantFibres;

namespace Cryolith.Content.Items.Armour.PlantFibreArmour
{
    [AutoloadEquip(EquipType.Head)]
    internal class FibreHelmet : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
            ArmorIDs.Head.Sets.DrawsBackHairWithoutHeadgear[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.buyPrice(gold: 1);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 2;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<FibreBreastPlate>() && legs.type == ModContent.ItemType<FibreGreaves>();
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.03f;
        }

        public override void UpdateArmorSet(Player player)
        {
            player.moveSpeed += 0.05f;
            player.GetDamage(DamageClass.Summon) += 0.07f;
            player.maxMinions += 1;
            player.statDefense += 1;
        }

        public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.Wood, 25);
            recipe.AddIngredient(ModContent.ItemType<PlantFibre>(), 5);
			recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}
    }
}