using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace ContentPack.ContentPackCode.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class BrokenSpark() : ContentPackRelic
{
    private bool _triggeredThisTurn;
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    
  public override Task BeforeSideTurnStart(
    PlayerChoiceContext choiceContext,
    CombatSide side,
    CombatState combatState)
  {
    if (side == Owner.Creature.Side)
    {
      _triggeredThisTurn = false;
    }
    return Task.CompletedTask;
  }

  public override async Task AfterOrbChanneled(    
    PlayerChoiceContext choiceContext,
    Player player,
    OrbModel orb)
  {
    var brokenSpark = this;
    if (player != brokenSpark.Owner || _triggeredThisTurn)
      return;
    if (orb is LightningOrb)
    {
      _triggeredThisTurn = true;
      await OrbCmd.Channel<FrostOrb>(choiceContext,  player);
      
    }
  } 
}