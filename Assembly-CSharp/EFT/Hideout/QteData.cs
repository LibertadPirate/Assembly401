using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013E2 RID: 5090
	[Serializable]
	public class QteData
	{
		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x0600A3A8 RID: 41896 RVA: 0x001E4AD8 File Offset: 0x001E2CD8
		// (set) Token: 0x0600A3A9 RID: 41897 RVA: 0x001E4AE0 File Offset: 0x001E2CE0
		[JsonProperty("Id")]
		public string Id { get; set; }

		// Token: 0x1700184B RID: 6219
		// (get) Token: 0x0600A3AA RID: 41898 RVA: 0x001E4AE9 File Offset: 0x001E2CE9
		// (set) Token: 0x0600A3AB RID: 41899 RVA: 0x001E4AF1 File Offset: 0x001E2CF1
		[JsonProperty("Type")]
		[SerializeField]
		public QteData.EQteActivityType Type { get; set; }

		// Token: 0x1700184C RID: 6220
		// (get) Token: 0x0600A3AC RID: 41900 RVA: 0x001E4AFA File Offset: 0x001E2CFA
		// (set) Token: 0x0600A3AD RID: 41901 RVA: 0x001E4B02 File Offset: 0x001E2D02
		[JsonProperty("Area")]
		public EAreaType AreaType { get; set; }

		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x0600A3AE RID: 41902 RVA: 0x001E4B0B File Offset: 0x001E2D0B
		// (set) Token: 0x0600A3AF RID: 41903 RVA: 0x001E4B13 File Offset: 0x001E2D13
		[JsonProperty("AreaLevel")]
		public int AreaLevel { get; set; }

		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x0600A3B0 RID: 41904 RVA: 0x001E4B1C File Offset: 0x001E2D1C
		// (set) Token: 0x0600A3B1 RID: 41905 RVA: 0x001E4B24 File Offset: 0x001E2D24
		[JsonProperty("QuickTimeEvents")]
		public QuickTimeEvent[] QuickTimeEvents { get; set; }

		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x0600A3B2 RID: 41906 RVA: 0x001E4B2D File Offset: 0x001E2D2D
		// (set) Token: 0x0600A3B3 RID: 41907 RVA: 0x001E4B35 File Offset: 0x001E2D35
		[JsonProperty("Requirements")]
		public Requirement[] Requirements { get; set; }

		// Token: 0x17001850 RID: 6224
		// (get) Token: 0x0600A3B4 RID: 41908 RVA: 0x001E4B3E File Offset: 0x001E2D3E
		// (set) Token: 0x0600A3B5 RID: 41909 RVA: 0x001E4B46 File Offset: 0x001E2D46
		[JsonProperty("Results")]
		public Dictionary<QteData.EQteEffectType, QteResult> Results { get; set; }

		// Token: 0x0600A3B6 RID: 41910 RVA: 0x004EC830 File Offset: 0x004EAA30
		public void Update(QteData backendData)
		{
			this.Id = backendData.Id;
			this.Type = backendData.Type;
			this.AreaType = backendData.AreaType;
			this.AreaLevel = backendData.AreaLevel;
			this.QuickTimeEvents = backendData.QuickTimeEvents;
			this.Requirements = backendData.Requirements;
			this.Results = backendData.Results;
		}

		// Token: 0x02002DB1 RID: 11697
		public enum EQteActivityType
		{
			// Token: 0x0400FEB1 RID: 65201
			Gym
		}

		// Token: 0x02002DB2 RID: 11698
		public enum EQteEffectType
		{
			// Token: 0x0400FEB3 RID: 65203
			FinishEffect,
			// Token: 0x0400FEB4 RID: 65204
			SingleSuccessEffect,
			// Token: 0x0400FEB5 RID: 65205
			SingleFailEffect
		}
	}
}
