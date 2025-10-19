using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D4C RID: 7500
	public class UiPools : MonoBehaviourSingleton<UiPools>
	{
		// Token: 0x0600E5A2 RID: 58786 RVA: 0x005A9A28 File Offset: 0x005A7C28
		public Task Init()
		{
			UiPools.Struct988 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.uiPools_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<UiPools.Struct988>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E5A3 RID: 58787 RVA: 0x005A9A6C File Offset: 0x005A7C6C
		public Task method_0(GDelegate62 yield)
		{
			UiPools.Struct989 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.uiPools_0 = this;
			@struct.yield = yield;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<UiPools.Struct989>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E5A4 RID: 58788 RVA: 0x005A9AB8 File Offset: 0x005A7CB8
		[CanBeNull]
		public T GetGameObject<T>(string path)
		{
			if (this.dictionary_0 == null)
			{
				Debug.LogError("UI pools not ready!");
				return default(T);
			}
			return this.dictionary_0[path].Task.Result.PopOrCreate(false).GetComponent<T>();
		}

		// Token: 0x0600E5A5 RID: 58789 RVA: 0x005A9B04 File Offset: 0x005A7D04
		public override void OnDestroy()
		{
			if (this.dictionary_0 == null)
			{
				return;
			}
			foreach (TaskCompletionSource<GInterface503> taskCompletionSource in this.dictionary_0.Values)
			{
				taskCompletionSource.Task.Result.Dispose();
			}
			base.OnDestroy();
		}

		// Token: 0x0400ADCB RID: 44491
		private const int int_0 = 120;

		// Token: 0x0400ADCC RID: 44492
		private readonly string[] string_0 = new string[]
		{
			"Prefabs/UGUI/Layouts/grid_layout",
			"Prefabs/UGUI/Layouts/slot_layout",
			"Prefabs/UGUI/Layouts/slot_selectable_layout",
			"Prefabs/UGUI/Layouts/slot_text_selectable_layout",
			"Prefabs/UGUI/Layouts/slot_insurance_layout",
			"Prefabs/UGUI/Layouts/quick_slot_layout",
			"Prefabs/UGUI/Layouts/trading_layout",
			"Prefabs/UGUI/Layouts/trading_player_layout",
			"Prefabs/UGUI/Layouts/insurance_layout",
			"Prefabs/UGUI/Layouts/quest_layout",
			"Prefabs/UGUI/Layouts/handover_layout",
			"Prefabs/UGUI/Layouts/ragfair_layout",
			"Prefabs/UGUI/Layouts/selectable_layout",
			"Prefabs/UGUI/Layouts/modding_selectable_layout",
			"Prefabs/UGUI/Layouts/dropdown_selectable_layout",
			"Prefabs/UGUI/Layouts/hideout_layout",
			"Prefabs/UGUI/Layouts/captcha_layout",
			"Prefabs/UGUI/Layouts/ragfair_selectable_layout",
			"Prefabs/UGUI/Layouts/ragfair_offer_layout",
			"Prefabs/UGUI/Layouts/arena_etf_transfer_layout",
			"Prefabs/UGUI/Layouts/fast_access_grenade_view_layout",
			"Prefabs/UGUI/Layouts/mailTransferItems_selectable_layout"
		};

		// Token: 0x0400ADCD RID: 44493
		private Dictionary<string, TaskCompletionSource<GInterface503>> dictionary_0;
	}
}
