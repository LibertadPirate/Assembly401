using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BBA RID: 3002
	public abstract class PerfectCullingBakingBehaviour : MonoBehaviour, GInterface111
	{
		// Token: 0x06005D99 RID: 23961 RVA: 0x001B6935 File Offset: 0x001B4B35
		public void AddSamplingProvider(GInterface115 samplingProvider)
		{
			this.SamplingProviders.Add(samplingProvider);
		}

		// Token: 0x06005D9A RID: 23962 RVA: 0x001B6944 File Offset: 0x001B4B44
		public void RemoveSamplingProvider(GInterface115 samplingProvider)
		{
			this.SamplingProviders.Remove(samplingProvider);
		}

		// Token: 0x06005D9B RID: 23963 RVA: 0x003F6310 File Offset: 0x003F4510
		public void InitializeAllSamplingProviders()
		{
			foreach (GInterface115 ginterface in this.SamplingProviders)
			{
				ginterface.InitializeSamplingProvider();
			}
		}

		// Token: 0x06005D9C RID: 23964 RVA: 0x003F6364 File Offset: 0x003F4564
		public bool SamplingProvidersIsPositionActive(Vector3 pos)
		{
			using (HashSet<GInterface115>.Enumerator enumerator = this.SamplingProviders.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.IsSamplingPositionActive(this, pos))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06005D9D RID: 23965 RVA: 0x001B6953 File Offset: 0x001B4B53
		// (set) Token: 0x06005D9E RID: 23966 RVA: 0x001B695B File Offset: 0x001B4B5B
		public virtual PerfectCullingBakeGroup[] bakeGroups
		{
			get
			{
				return this._bakeGroups;
			}
			set
			{
				this._bakeGroups = value;
			}
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06005D9F RID: 23967 RVA: 0x001B6964 File Offset: 0x001B4B64
		// (set) Token: 0x06005DA0 RID: 23968 RVA: 0x001B696C File Offset: 0x001B4B6C
		public virtual List<Renderer> additionalOccluders
		{
			get
			{
				return this._additionalOccluders;
			}
			set
			{
				this._additionalOccluders = value;
			}
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06005DA1 RID: 23969 RVA: 0x001B6975 File Offset: 0x001B4B75
		public virtual PerfectCullingBakeData BakeData { get; }

		// Token: 0x06005DA2 RID: 23970 RVA: 0x001B697D File Offset: 0x001B4B7D
		public virtual void Start()
		{
		}

		// Token: 0x06005DA3 RID: 23971 RVA: 0x003F63C0 File Offset: 0x003F45C0
		public void ToggleAllRenderers(bool state, bool forceNullCheck = false)
		{
			PerfectCullingBakeGroup[] bakeGroups = this.bakeGroups;
			for (int i = 0; i < bakeGroups.Length; i++)
			{
				bakeGroups[i].Toggle(state);
			}
		}

		// Token: 0x06005DA4 RID: 23972 RVA: 0x001B697F File Offset: 0x001B4B7F
		public virtual void SetBakeData(PerfectCullingBakeData bakeData)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005DA5 RID: 23973 RVA: 0x001B6986 File Offset: 0x001B4B86
		public virtual List<Vector3> GetSamplingPositions(Space space = Space.Self)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005DA6 RID: 23974 RVA: 0x001B698D File Offset: 0x001B4B8D
		public virtual Vector3 GetWorldPositionForIndex(int index)
		{
			return Vector3.zero;
		}

		// Token: 0x06005DA7 RID: 23975 RVA: 0x001B6994 File Offset: 0x001B4B94
		public virtual void GetIndicesForWorldPos(Vector3 worldPos, List<ushort> indices)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005DA8 RID: 23976 RVA: 0x001B699B File Offset: 0x001B4B9B
		public virtual int GetIndexForWorldPos(Vector3 worldPos, out bool isOutOfBounds)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005DA9 RID: 23977 RVA: 0x001B69A2 File Offset: 0x001B4BA2
		public virtual void GetIndicesForIndex(int index, List<ushort> indices)
		{
			this.BakeData.SampleAtIndex(index, indices);
		}

		// Token: 0x06005DAA RID: 23978 RVA: 0x001B69B1 File Offset: 0x001B4BB1
		public virtual bool PreBake()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005DAB RID: 23979 RVA: 0x001B69B8 File Offset: 0x001B4BB8
		public virtual void PostBake()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005DAC RID: 23980 RVA: 0x001B69BF File Offset: 0x001B4BBF
		public virtual int GetBakeHash()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005DAD RID: 23981 RVA: 0x001B69C6 File Offset: 0x001B4BC6
		public virtual void CullAdditionalOccluders(ref HashSet<Renderer> additionalOccluders)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005DAE RID: 23982 RVA: 0x001B69CD File Offset: 0x001B4BCD
		public virtual void InitializeBake()
		{
		}

		// Token: 0x06005DAF RID: 23983 RVA: 0x001B69CF File Offset: 0x001B4BCF
		public virtual void PostProcessBakeData(PerfectCullingBakeData data)
		{
		}

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06005DB0 RID: 23984 RVA: 0x001B69D1 File Offset: 0x001B4BD1
		// (set) Token: 0x06005DB1 RID: 23985 RVA: 0x001B69D8 File Offset: 0x001B4BD8
		public static bool IsBakeActive { get; set; }

		// Token: 0x06005DB2 RID: 23986 RVA: 0x001B69E0 File Offset: 0x001B4BE0
		public PerfectCullingBakingBehaviour()
		{
		}

		// Token: 0x04005306 RID: 21254
		private static GInterface115 ginterface115_0 = new GClass1230();

		// Token: 0x04005307 RID: 21255
		public HashSet<GInterface115> SamplingProviders = new HashSet<GInterface115>
		{
			PerfectCullingBakingBehaviour.ginterface115_0
		};

		// Token: 0x04005308 RID: 21256
		[SerializeField]
		[HideInInspector]
		public PerfectCullingBakeGroup[] _bakeGroups = Array.Empty<PerfectCullingBakeGroup>();

		// Token: 0x04005309 RID: 21257
		[SerializeField]
		public List<Renderer> _additionalOccluders = new List<Renderer>();

		// Token: 0x0400530A RID: 21258
		[CompilerGenerated]
		private readonly PerfectCullingBakeData perfectCullingBakeData_0;

		// Token: 0x0400530B RID: 21259
		[NonSerialized]
		public int TotalVertexCount;

		// Token: 0x0400530C RID: 21260
		[CompilerGenerated]
		private static bool bool_0;
	}
}
