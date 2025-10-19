using System;
using System.Linq;

namespace EFT.Interactive
{
	// Token: 0x02001CBD RID: 7357
	public class SharedExfiltrationPoint : ScavExfiltrationPoint
	{
		// Token: 0x0600E0D3 RID: 57555 RVA: 0x00598344 File Offset: 0x00596544
		public override bool InfiltrationMatch(Player player)
		{
			return player.Profile.Info.Side == EPlayerSide.Savage || (!string.IsNullOrEmpty(player.Profile.Info.EntryPoint) && this.EligibleEntryPoints.Contains(player.Profile.Info.EntryPoint.ToLower()));
		}

		// Token: 0x0400A9D3 RID: 43475
		public bool IsMandatoryForScavs;
	}
}
