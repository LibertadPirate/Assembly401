using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DC0 RID: 7616
	[ExecuteInEditMode]
	[UsedImplicitly]
	public class ToggleGroupEFT : MonoBehaviour
	{
		// Token: 0x0600E968 RID: 59752 RVA: 0x00213DE9 File Offset: 0x00211FE9
		public void Register(ToggleEFT newToggle)
		{
			this.hashSet_0.Add(newToggle);
		}

		// Token: 0x0600E969 RID: 59753 RVA: 0x00213DF8 File Offset: 0x00211FF8
		public void Unregister(ToggleEFT toggle)
		{
			this.hashSet_0.Remove(toggle);
		}

		// Token: 0x0600E96A RID: 59754 RVA: 0x005B6CA8 File Offset: 0x005B4EA8
		public bool TrySwitchState(ToggleEFT fromToggle, bool toOnState)
		{
			if (toOnState)
			{
				foreach (ToggleEFT toggleEFT in this.hashSet_0)
				{
					if (toggleEFT != fromToggle && toggleEFT.IsOn)
					{
						toggleEFT.Show(ToggleEFT.EToggleState.Off);
					}
				}
				return true;
			}
			if (this._allowAllOff)
			{
				return true;
			}
			foreach (ToggleEFT toggleEFT2 in this.hashSet_0)
			{
				if (toggleEFT2 != fromToggle && toggleEFT2.IsOn)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400B131 RID: 45361
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private bool _allowAllOff;

		// Token: 0x0400B132 RID: 45362
		private readonly HashSet<ToggleEFT> hashSet_0 = new HashSet<ToggleEFT>();
	}
}
