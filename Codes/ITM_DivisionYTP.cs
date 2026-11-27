using UnityEngine;

namespace ItemObjectExample
{
    public class ITM_DivisionYTP : Item
    {
        public override bool Use(PlayerManager pm) //The code executed when the item is in use.
        {
            Singleton<CoreGameManager>.Instance.AddPoints(75, pm.playerNumber, true); //Add 75 YTPs for the player who picked up the item.

            Object.Destroy(this.gameObject);
            return true; //If true, the item will be consumed; If false, the item will not be consumed.
        }
    }
}
