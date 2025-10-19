using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000AB1 RID: 2737
	[RequireComponent(typeof(BoxCollider))]
	[Serializable]
	public class MultiWindowPortal : BaseSpatialAudioPortal, IIdentifiable
	{
		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x0600587E RID: 22654 RVA: 0x001B32C9 File Offset: 0x001B14C9
		public IReadOnlyCollection<string> Ids
		{
			get
			{
				return this._windowsMap.Keys;
			}
		}

		// Token: 0x0600587F RID: 22655 RVA: 0x001B32D6 File Offset: 0x001B14D6
		public override void Subscribe()
		{
			WindowBreaker.OnWindowHitAction += this.method_8;
			base.Subscribe();
		}

		// Token: 0x06005880 RID: 22656 RVA: 0x001B32EF File Offset: 0x001B14EF
		public override void Unsubscribe()
		{
			WindowBreaker.OnWindowHitAction -= this.method_8;
			base.Unsubscribe();
		}

		// Token: 0x06005881 RID: 22657 RVA: 0x003E6C98 File Offset: 0x003E4E98
		public override Task Init()
		{
			MultiWindowPortal.Struct211 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.multiWindowPortal_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MultiWindowPortal.Struct211>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06005882 RID: 22658 RVA: 0x003E6CDC File Offset: 0x003E4EDC
		public override void SyncState()
		{
			foreach (MultiWindowPortal.WindowData windowData in this._serializedWindowsData)
			{
				WindowBreaker windowBreaker;
				if (Singleton<GameWorld>.Instance.Windows.TryGetByKey(windowData.windowID.GetHashCode(), out windowBreaker) && (windowBreaker.IsDamaged || windowBreaker.BrakeByDefault))
				{
					this._windowsMap.Remove(windowData.windowID);
					this.method_9(windowData);
					this.method_10(windowData);
					this.method_11(windowData);
					if (base.State == BaseSpatialAudioPortal.PortalState.Open)
					{
						this.method_7();
						return;
					}
					base.SetPortalOpen(false);
				}
			}
			base.SyncState();
		}

		// Token: 0x06005883 RID: 22659 RVA: 0x001B3308 File Offset: 0x001B1508
		public void method_7()
		{
			GlobalEventHandlerClass.CreateEvent<GClass3568>().Invoke(base.ID, BaseSpatialAudioPortal.PortalState.Open, base.PortalClosureLevel, this.Depth, this.traversalMaxCost);
		}

		// Token: 0x06005884 RID: 22660 RVA: 0x003E6D9C File Offset: 0x003E4F9C
		public void method_8(WindowBreaker breaker, DamageInfoStruct info, WindowBreakingConfig.Crack crack, float damage)
		{
			MultiWindowPortal.WindowData data;
			if (!this._windowsMap.TryGetValue(breaker.Id, out data))
			{
				return;
			}
			this._windowsMap.Remove(breaker.Id);
			this.method_9(data);
			this.method_10(data);
			this.method_11(data);
			if (base.State == BaseSpatialAudioPortal.PortalState.Open)
			{
				this.method_7();
				return;
			}
			if (breaker.IsDamaged)
			{
				base.SetPortalOpen(false);
			}
		}

		// Token: 0x06005885 RID: 22661 RVA: 0x003E6E04 File Offset: 0x003E5004
		public void method_9(MultiWindowPortal.WindowData data)
		{
			if (data == null)
			{
				return;
			}
			if (this._windowsMap.Count == 0)
			{
				this.traversalMaxCost = this._totalTraversalMaxCost;
				this._freeAreaTraversalCost = this._totalTraversalMaxCost;
				return;
			}
			float freeAreaTraversalCost = Mathf.Clamp(Mathf.Min(this.traversalMaxCost, data.traversalCost), this._totalTraversalMaxCost, 1f);
			this._freeAreaTraversalCost = freeAreaTraversalCost;
			this.traversalMaxCost = Mathf.Clamp(this._freeAreaTraversalCost, this._totalTraversalMaxCost, 1f);
		}

		// Token: 0x06005886 RID: 22662 RVA: 0x003E6E80 File Offset: 0x003E5080
		public void method_10(MultiWindowPortal.WindowData data)
		{
			if (data == null)
			{
				return;
			}
			if (this._windowsMap.Count == 0)
			{
				this.Depth = this._totalDepth;
				this._freeAreaDepth = this.Depth;
				return;
			}
			float num = data.occupiedRatio / this._totalOccupiedRatio;
			float num2 = this._totalDepth - this._freeAreaDepth;
			this.Depth = Mathf.Clamp(this.Depth + num * num2, this._freeAreaDepth, this._totalDepth);
			this._freeAreaDepth = this.Depth;
		}

		// Token: 0x06005887 RID: 22663 RVA: 0x001B332D File Offset: 0x001B152D
		public void method_11(MultiWindowPortal.WindowData data)
		{
			if (data == null)
			{
				return;
			}
			if (this._windowsMap.Count == 0)
			{
				this._freeArea = this._totalArea;
				return;
			}
			this._freeArea = Mathf.Min(this._freeArea + data.area, this._totalArea);
		}

		// Token: 0x06005889 RID: 22665 RVA: 0x001B3389 File Offset: 0x001B1589
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_12()
		{
			return base.Init();
		}

		// Token: 0x04004D66 RID: 19814
		[SerializeField]
		private List<MultiWindowPortal.WindowData> _serializedWindowsData = new List<MultiWindowPortal.WindowData>();

		// Token: 0x04004D67 RID: 19815
		[SerializeField]
		private float _totalOccupiedArea;

		// Token: 0x04004D68 RID: 19816
		[SerializeField]
		private float _totalOccupiedRatio;

		// Token: 0x04004D69 RID: 19817
		[SerializeField]
		private float _freeAreaTraversalCost;

		// Token: 0x04004D6A RID: 19818
		[SerializeField]
		private float _totalTraversalMaxCost;

		// Token: 0x04004D6B RID: 19819
		[SerializeField]
		private float _totalDepth;

		// Token: 0x04004D6C RID: 19820
		[SerializeField]
		private float _freeAreaDepth;

		// Token: 0x04004D6D RID: 19821
		[SerializeField]
		private Vector2 _freeAreaSize;

		// Token: 0x04004D6E RID: 19822
		[SerializeField]
		private float _freeArea;

		// Token: 0x04004D6F RID: 19823
		[SerializeField]
		private float _totalArea;

		// Token: 0x04004D70 RID: 19824
		[SerializeField]
		private Vector2 _totalAreaSize;

		// Token: 0x04004D71 RID: 19825
		private Dictionary<string, MultiWindowPortal.WindowData> _windowsMap = new Dictionary<string, MultiWindowPortal.WindowData>();

		// Token: 0x020026AB RID: 9899
		[Serializable]
		public class WindowData
		{
			// Token: 0x0400E1B8 RID: 57784
			public string windowID;

			// Token: 0x0400E1B9 RID: 57785
			public float occupiedRatio;

			// Token: 0x0400E1BA RID: 57786
			public float traversalCost;

			// Token: 0x0400E1BB RID: 57787
			public Vector2 size;

			// Token: 0x0400E1BC RID: 57788
			public float area;

			// Token: 0x0400E1BD RID: 57789
			public float depth;

			// Token: 0x0400E1BE RID: 57790
			[HideInInspector]
			public Vector3 colliderCenter;

			// Token: 0x0400E1BF RID: 57791
			[HideInInspector]
			public Quaternion colliderRotation;
		}
	}
}
