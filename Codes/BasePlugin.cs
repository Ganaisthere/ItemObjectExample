using BepInEx;
using HarmonyLib;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.ObjectCreation;
using MTM101BaldAPI.Registers;
using System.Collections;
using System.IO;
using UnityEngine;

namespace ItemObjectExample
{
    [BepInPlugin("ganaisthere.plus.itemobjectexample", "ItemObject Example", "0.1.0.0")] //The mod's GUID, name and version number.
    [BepInDependency("mtm101.rulerp.bbplus.baldidevapi")] //The dependency mod (GUID) of this mod, without this dependency mod installed, the mod will not be loaded.

    public class BasePlugin : BaseUnityPlugin
    {
        public static AssetManager AssetMan = new AssetManager(); //Store the resources of this mod.

        //----------------------------------------

        public void Awake()
        {
            new Harmony(Info.Metadata.GUID).PatchAll(); //Load all the code for this mod.

            LoadingEvents.RegisterOnAssetsLoaded(Info, CreateItems(), LoadingEventOrder.Pre); //Run this code "CreateItems()" when loading resources in MTMAPI.

            GeneratorManagement.Register(this, GenerationModType.Addend, ChangeGenerator); //Run this code "ChangeGenerator" when MTMAPI modifying floor generation.
        }

        public IEnumerator CreateItems()
        {
            yield return 5; //The number must be greater than or equal to the number of 'yield return (string);' codes below.
            yield return "Creating Item..."; //The return string will be displayed on the MTMAPI loading interface.

            yield return "Adding Small Sprite...";

            string Icon_Small_FilePath = Path.Combine(AssetLoader.GetModPath(this), "DivisionYTPIcon_Small.png"); //The path of the "Small" item texture file (Item's texture in the Item Slots), Equivalent to the 'BALDI_Data/StreamingAssets/Modded/ganaisthere.plus.itemobjectexample/DivisionYTPIcon_Small.png' path.
            Sprite Icon_Small_Sprite = AssetLoader.SpriteFromFile(Icon_Small_FilePath, new Vector2(0.5f, 0.5f), 25f); //Create the "Small" item sprite.
            AssetMan.Add<Sprite>("DivisionYTPIcon_Small", Icon_Small_Sprite); //Add this Sprite to the AssetManger storage of this mod.

            yield return "Adding Large Sprite...";

            string Icon_Large_FilePath = Path.Combine(AssetLoader.GetModPath(this), "DivisionYTPIcon_Large.png"); //The path of the "Large" item texture file (Item's texture in the Pickup), Equivalent to the 'BALDI_Data/StreamingAssets/Modded/ganaisthere.plus.itemobjectexample/DivisionYTPIcon_Large.png' path.
            Sprite Icon_Large_Sprite = AssetLoader.SpriteFromFile(Icon_Large_FilePath, new Vector2(0.5f, 0.5f), 50f); //Create the "Large" item sprite.
            AssetMan.Add<Sprite>("DivisionYTPIcon_Large", Icon_Large_Sprite); //Add this Sprite to the AssetManger storage of this mod.

            yield return "Building ItemObject...";

            ItemObject DivisionYTP = new ItemBuilder(Info) //Build a new Item: DivisionYTP
                .SetNameAndDescription("Itm_DivisionYTP", "Desc_DivisionYTP") //Localization key for item name and introduction.
                .SetEnum("DivisionYTP")
                .SetSprites(Icon_Small_Sprite, Icon_Large_Sprite) //The sprite of "small" and "large" items.
                .SetItemComponent<ITM_DivisionYTP>() //Characteristics of the item. (When an item is used, the 'Use()' code in the 'ITM_SivisionYTP' class will be executed.)
                .SetShopPrice(300) //The price of the item in Pitstop.
                .SetGeneratorCost(15) //The floor generator generates the 'cost' of this item: the lower this value, the more common the item is.
                .SetMeta(
                    ItemFlags.InstantUse, //The default is 'ItemFlags.None', but because this item needs to be automatically used when picked up - Just like other YTPs - It is set to 'ItemFlags.InstantUse'.
                    new string[]
                    {
                        "DivisionYTP",
                        "YTP",
                        "RMS_Trading_Common" //The tags of items, some other mods use these tags to determine items.
                    })
                .SetAsInstantUse() //Set this item as a type that can be automatically used upon picking up. (If you don't want this, just delete this line of code.)
                .Build(); //Complete the creation of the item.

            AssetMan.Add<ItemObject>("DivisionYTP", DivisionYTP); //Add this ItemObject to the AssetManger storage of this mod.

            yield return "Adding LocalizationFile...";

            string LocalizationFilePath = Path.Combine(AssetLoader.GetModPath(this), "Subtitles_English.json"); //The path of the localized translation file, Equivalent to the 'BALDI_Data/StreamingAssets/Modded/ganaisthere.plus.itemobjectexample/Subtitles_English.json' path.
            AssetLoader.LocalizationFromFile(LocalizationFilePath, Language.English); //Add the localized translation file to the English Language.
            
            yield break;
        }

        internal void ChangeGenerator(string floorName, int floorNumber, SceneObject sceneObject)
        {
            if (floorName.StartsWith("F") || floorName == "END") //If the floor name starts with "F" (F1/F2/F3/F4/F5), or if the floor is an Endless mode floor.
            {
                CustomLevelObject[] customLevelObjects = CustomLevelObjectExtensions.GetCustomLevelObjects(sceneObject); //Obtain the generator data for that floor.
                foreach (CustomLevelObject customLevelObject in customLevelObjects)
                {
                    customLevelObject.potentialItems = customLevelObject.potentialItems.AddToArray(
                            new WeightedItemObject()
                            {
                                selection = AssetMan.Get<ItemObject>("DivisionYTP"), //Selection of items. (Get the ItemObject in the AssetManager of this mod)
                                weight = 1000 //The weight of item generation, the larger the number, the more common the item.
                            }
                        ); //Add this item to the floor generation.
                }

                sceneObject.shopItems = sceneObject.shopItems.AddToArray(
                        new WeightedItemObject()
                        {
                            selection = AssetMan.Get<ItemObject>("DivisionYTP"), //Selection of items. (Get the ItemObject in the AssetManager of this mod)
                            weight = 1000 //The weight of item generation, the larger the number, the more common the item.
                        } //Add this item to the Johnny's Store on this floor.
                    );
            }
        }
    }
}
