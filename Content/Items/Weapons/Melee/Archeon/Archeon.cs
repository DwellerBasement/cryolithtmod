using Cryolith.Content.Items.Materials.ArcheaicCore;
using Cryolith.Content.Items.Materials.ArcheaicCore;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.Content.Items.Weapons.Melee.Archeon
{

	//for pre skeletron alternative to blade of grass/volcano

	public class Archeon : ModItem
	{
		public override void SetDefaults()
		{
			Item.damage = 21;
			Item.DamageType = DamageClass.Melee;
			Item.width = 80;
			Item.height = 80;
			Item.useTime = 15;
			Item.useAnimation = 15;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 9;
			Item.value = Item.buyPrice(silver: 50);
			Item.rare = ItemRarityID.Orange;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
		}

		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.PlatinumBar, 10);
			recipe.AddIngredient(ItemID.Feather, 5);
			recipe.AddIngredient(ItemID.Feather, 5);
			recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}
	}
}
