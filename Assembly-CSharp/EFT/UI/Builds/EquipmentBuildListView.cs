using System;
using System.Runtime.CompilerServices;
using EFT.Builds;
using EFT.HealthSystem;
using EFT.UI.Health;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Builds
{
	// Token: 0x020020C2 RID: 8386
	[UsedImplicitly]
	public class EquipmentBuildListView : BuildListView<GClass3749<GClass3953>, GClass3953>
	{
		// Token: 0x0601062C RID: 67116 RVA: 0x00628F88 File Offset: 0x00627188
		public void Show(GClass3749<GClass3953> buildWrapper, [TupleElementNames(new string[]
		{
			"currWeight",
			"lowWeight",
			"highWeight"
		})] ValueTuple<float, float, float>? weightParameters)
		{
			base.Show(buildWrapper);
			this._mannequinStorageIcon.SetActive(buildWrapper.Build.BuildType == EEquipmentBuildType.Storage);
			if (weightParameters == null)
			{
				return;
			}
			ValueTuple<float, float, float> value = weightParameters.Value;
			float item = value.Item1;
			float item2 = value.Item2;
			float item3 = value.Item3;
			this._weight.SetParameterValue(new ValueStruct
			{
				Current = item,
				Maximum = item3
			}, 0f, 1, false, false);
			this._weight.SetWarningColor(item > item2, item < item3);
		}

		// Token: 0x0400C9E0 RID: 51680
		[SerializeField]
		private HealthParameterPanel _weight;

		// Token: 0x0400C9E1 RID: 51681
		[SerializeField]
		private GameObject _mannequinStorageIcon;
	}
}
