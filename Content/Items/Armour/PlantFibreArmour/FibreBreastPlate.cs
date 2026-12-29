using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Creative;
using Cryolith.Content.Items.Materials.PlantFibres;


namespace Cryolith.Content.Items.Armour.PlantFibreArmour
{
    [AutoloadEquip(EquipType.Body)]
    internal class FibreBreastPlate : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.buyPrice(gold: 1);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.06f;

        }

        public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.Wood, 30);
            recipe.AddIngredient(ModContent.ItemType<PlantFibre>(), 10);
			recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}
    }
}  

