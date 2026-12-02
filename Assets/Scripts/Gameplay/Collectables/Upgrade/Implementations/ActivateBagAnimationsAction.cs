using CopperRunner.Gameplay.Upgrade;
using UnityEngine;

[System.Serializable]
public class ActivateBagAnimationsAction : UpgradeAction
{
    public override void ActivateUpgrade(UpgradeData upgradeData)
    {
        GameManager.Instance.ActivePlayer.HasBag = true;
    }
}
