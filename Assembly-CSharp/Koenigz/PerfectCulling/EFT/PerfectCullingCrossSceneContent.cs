using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BFB RID: 3067
	public abstract class PerfectCullingCrossSceneContent : MonoBehaviour, GInterface116
	{
		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06005F04 RID: 24324 RVA: 0x001B77B2 File Offset: 0x001B59B2
		public int ContentGroupId
		{
			get
			{
				return this._contentGroupId;
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06005F05 RID: 24325 RVA: 0x001B77BA File Offset: 0x001B59BA
		public int ContentHash
		{
			get
			{
				return this._contentHash;
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06005F06 RID: 24326 RVA: 0x001B77C2 File Offset: 0x001B59C2
		public PerfectCullingBakeGroup[] BakeGroups
		{
			get
			{
				return this._bakeGroups;
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06005F07 RID: 24327 RVA: 0x001B77CA File Offset: 0x001B59CA
		public Vector2Int IndexSpan
		{
			get
			{
				return this._indexSpan;
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06005F08 RID: 24328 RVA: 0x001B77D2 File Offset: 0x001B59D2
		// (set) Token: 0x06005F09 RID: 24329 RVA: 0x001B77DA File Offset: 0x001B59DA
		public PerfectCullingCrossSceneGroup RuntimeCullingGroup { get; set; }

		// Token: 0x06005F0A RID: 24330 RVA: 0x003FBCC0 File Offset: 0x003F9EC0
		public virtual void OnBakedLODVisbilityChanged(ScreenDistanceSwitcher bakeLOD, bool isVisible)
		{
			if (ScreenDistanceSwitcher.Boolean_0 && !(this.RuntimeCullingGroup == null))
			{
				for (int i = 0; i < this._bakeGroups.Length; i++)
				{
					this._bakeGroups[i].RuntimeSetForceRenderingOff(isVisible);
				}
				return;
			}
		}

		// Token: 0x06005F0B RID: 24331 RVA: 0x001B77E3 File Offset: 0x001B59E3
		public PerfectCullingCrossSceneContent()
		{
		}

		// Token: 0x040053FE RID: 21502
		public const int INVALID_CONTENT_GROUP_ID = -2147483648;

		// Token: 0x040053FF RID: 21503
		[HideInInspector]
		[SerializeField]
		protected int _contentGroupId = int.MinValue;

		// Token: 0x04005400 RID: 21504
		[HideInInspector]
		[SerializeField]
		protected int _contentHash;

		// Token: 0x04005401 RID: 21505
		[SerializeField]
		protected PerfectCullingBakeGroup[] _bakeGroups;

		// Token: 0x04005402 RID: 21506
		[SerializeField]
		protected Vector2Int _indexSpan;

		// Token: 0x04005403 RID: 21507
		[CompilerGenerated]
		private PerfectCullingCrossSceneGroup perfectCullingCrossSceneGroup_0;
	}
}
