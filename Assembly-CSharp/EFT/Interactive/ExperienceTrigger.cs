using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CCE RID: 7374
	public class ExperienceTrigger : TriggerWithId
	{
		// Token: 0x0600E199 RID: 57753 RVA: 0x0020E14E File Offset: 0x0020C34E
		public new void Awake()
		{
			base.gameObject.layer = LayerMask.NameToLayer("Triggers");
		}

		// Token: 0x0600E19A RID: 57754 RVA: 0x0020E165 File Offset: 0x0020C365
		public override void TriggerEnter(Player player)
		{
			base.TriggerEnter(player);
			player.SpecialPlaceVisited(base.Id, this._experience);
		}

		// Token: 0x0400AA4E RID: 43598
		[SerializeField]
		private int _experience;
	}
}
