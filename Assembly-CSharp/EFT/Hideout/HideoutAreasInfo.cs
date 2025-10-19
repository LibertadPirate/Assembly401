using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001427 RID: 5159
	public class HideoutAreasInfo : SerializedScriptableObject
	{
		// Token: 0x170018B3 RID: 6323
		// (get) Token: 0x0600A59A RID: 42394 RVA: 0x001E5EAF File Offset: 0x001E40AF
		public IEnumerable<AreaTemplate> Templates
		{
			get
			{
				return this._areas.Values;
			}
		}

		// Token: 0x0600A59B RID: 42395 RVA: 0x004F2078 File Offset: 0x004F0278
		public static void Load()
		{
			HideoutAreasInfo.Struct677 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<HideoutAreasInfo.Struct677>(ref @struct);
		}

		// Token: 0x0600A59C RID: 42396 RVA: 0x004F20A8 File Offset: 0x004F02A8
		public static Task<HideoutAreasInfo> LoadAsync()
		{
			HideoutAreasInfo.Struct678 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<HideoutAreasInfo>.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutAreasInfo.Struct678>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400861A RID: 34330
		[SerializeField]
		private Dictionary<EAreaType, AreaTemplate> _areas;
	}
}
