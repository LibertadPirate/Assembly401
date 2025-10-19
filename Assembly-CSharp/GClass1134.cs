using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x02000A98 RID: 2712
public class GClass1134 : GClass1128
{
	// Token: 0x17000C7E RID: 3198
	// (get) Token: 0x06005706 RID: 22278 RVA: 0x001B24B6 File Offset: 0x001B06B6
	public bool IsCalculating
	{
		get
		{
			return this.Bool_1;
		}
	}

	// Token: 0x06005707 RID: 22279 RVA: 0x003E2380 File Offset: 0x003E0580
	public GClass1134(AudioOcclusionSettings occlusionSettings, SpatialAudioSystem system) : base(system)
	{
		CommonOcclusionSettings commonSettings = occlusionSettings.commonSettings;
		QueryParameters queryParameters = new QueryParameters(commonSettings.occlusionLayerMask, false, QueryTriggerInteraction.UseGlobal, false);
		this.Float_2 = commonSettings.maxDistance;
		this.LayerMask_0 = commonSettings.occlusionLayerMask;
		this.Float_3 = commonSettings.transmissionThreshold;
		this.Float_4 = commonSettings.diffractionThreshold;
		this.Float_5 = occlusionSettings.transmissionSettings.minClearPathScore;
		this.Ginterface89_0 = new GClass1168(occlusionSettings.reflectionSettings, queryParameters, this.Float_2);
		this.Ginterface89_1 = new GClass1167(occlusionSettings.diffractionSettings, queryParameters, this.Float_2);
		this.Gclass1170_0 = new GClass1170(occlusionSettings.transmissionSettings, queryParameters, this.Float_2);
		this.Gclass1160_0 = new GClass1160();
		this.Gclass1160_0.SetThreshold(commonSettings.GetPositionThresholdByQuality());
		this.List_0 = new List<GInterface89>
		{
			this.Ginterface89_0,
			this.Ginterface89_1,
			this.Gclass1170_0
		};
		this.Gclass1180_0 = new GClass1180(256, 128, 64);
	}

	// Token: 0x06005708 RID: 22280 RVA: 0x003E24B8 File Offset: 0x003E06B8
	public override void OnWarmUp()
	{
		GClass1138 data = GClass3670.GetData<GClass1138>();
		RoomPair value = data.RoomPairsByID.FirstOrDefault<KeyValuePair<uint, RoomPair>>().Value;
		SpatialAudioRoom spatialAudioRoom;
		SpatialAudioRoom spatialAudioRoom2;
		if (value != null && data.RoomsByID.TryGetValue(value.FirstRoomID, out spatialAudioRoom) && data.RoomsByID.TryGetValue(value.SecondRoomID, out spatialAudioRoom2))
		{
			this.method_0(this.Ginterface89_0, spatialAudioRoom.Position, spatialAudioRoom2.Position, 10000f);
			this.method_0(this.Gclass1170_0, spatialAudioRoom.Position, spatialAudioRoom2.Position, 10000f);
			this.method_0(this.Ginterface89_1, spatialAudioRoom.Position, spatialAudioRoom2.Position, 10000f);
		}
	}

	// Token: 0x06005709 RID: 22281 RVA: 0x003E256C File Offset: 0x003E076C
	public void method_0(GInterface89 occlusionCalculator, Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance)
	{
		occlusionCalculator.StartCalculation(listenerPosition, sourcePosition, maxDistance, 1f, default(JobHandle));
		occlusionCalculator.UpdateCalculationStep(default(JobHandle));
		occlusionCalculator.CompleteCalculation();
	}

	// Token: 0x0600570A RID: 22282 RVA: 0x003E25A8 File Offset: 0x003E07A8
	public void StartCalculation(Vector3 listenerPosition, Vector3 sourcePosition, float maxDistance, float sqrMaxDistance)
	{
		this.EcombinedStep_0 = GClass1134.ECombinedStep.Idle;
		this.Bool_3 = false;
		this.Bool_4 = false;
		this.Bool_5 = false;
		this.Float_8 = 0f;
		this.Float_9 = 0f;
		this.Float_10 = 0f;
		this.Vector3_0 = listenerPosition;
		this.Vector3_1 = sourcePosition;
		this.Float_7 = maxDistance;
		float num = math.distancesq(sourcePosition, listenerPosition);
		this.Float_6 = sqrMaxDistance;
		if (num > sqrMaxDistance)
		{
			this.LastAggregateResult = GStruct107.Clear;
			this.Bool_1 = false;
			this.Bool_2 = false;
			this.EcombinedStep_0 = GClass1134.ECombinedStep.Complete;
			return;
		}
		this.Int_0 = this.Gclass1180_0.CalculatePriority(num, sqrMaxDistance);
		float qualityFactor = 0.3f;
		this.Gclass1170_0.CheckHeight = false;
		this.Bool_3 = true;
		this.Bool_4 = false;
		this.Bool_5 = false;
		this.JobHandle_1 = this.Gclass1170_0.StartCalculation(listenerPosition, sourcePosition, this.Float_7, qualityFactor, default(JobHandle));
		this.EcombinedStep_0 = GClass1134.ECombinedStep.DirectTestScheduled;
		this.Bool_1 = true;
		this.Bool_2 = false;
	}

	// Token: 0x0600570B RID: 22283 RVA: 0x003E26BC File Offset: 0x003E08BC
	public void method_1()
	{
		if (this.Bool_5)
		{
			this.JobHandle_0 = this.Ginterface89_0.UpdateCalculationStep(this.JobHandle_0);
		}
		if (this.Bool_4)
		{
			this.JobHandle_2 = this.Ginterface89_1.UpdateCalculationStep(this.JobHandle_2);
		}
		if (this.Bool_3)
		{
			this.JobHandle_1 = this.Gclass1170_0.UpdateCalculationStep(this.JobHandle_1);
		}
		this.Bool_1 = ((this.Bool_5 && this.Ginterface89_0.IsCalculationInProgress) || (this.Bool_4 && this.Ginterface89_1.IsCalculationInProgress) || (this.Bool_3 && this.Gclass1170_0.IsCalculationInProgress));
	}

	// Token: 0x0600570C RID: 22284 RVA: 0x003E2770 File Offset: 0x003E0970
	public GStruct107 FinalizeAndGetAggregateResult()
	{
		this.Ginterface89_0.CompleteCalculation();
		this.Ginterface89_1.CompleteCalculation();
		this.Gclass1170_0.CompleteCalculation();
		this.Bool_1 = false;
		this.Bool_2 = false;
		float normalizedPathScore = this.Ginterface89_0.GetNormalizedPathScore();
		float normalizedPathScore2 = this.Ginterface89_1.GetNormalizedPathScore();
		float normalizedPathScore3 = this.Gclass1170_0.GetNormalizedPathScore();
		GStruct107 gstruct = new GStruct107
		{
			reflectionScore = normalizedPathScore,
			diffractionScore = normalizedPathScore2,
			transmissionScore = normalizedPathScore3
		};
		this.LastAggregateResult = gstruct;
		return gstruct;
	}

	// Token: 0x17000C7F RID: 3199
	// (get) Token: 0x0600570D RID: 22285 RVA: 0x001B24BE File Offset: 0x001B06BE
	// (set) Token: 0x0600570E RID: 22286 RVA: 0x001B24C6 File Offset: 0x001B06C6
	public GStruct107 LastAggregateResult { get; set; } = GStruct107.Clear;

	// Token: 0x0600570F RID: 22287 RVA: 0x003E27FC File Offset: 0x003E09FC
	public override float GetScore()
	{
		GStruct107 lastAggregateResult = this.LastAggregateResult;
		int num = 0;
		float num2 = 0f;
		if (this.Bool_3)
		{
			num2 += lastAggregateResult.transmissionScore;
			num++;
		}
		if (this.Bool_4)
		{
			num2 += lastAggregateResult.diffractionScore;
			num++;
		}
		if (this.Bool_5)
		{
			num2 += lastAggregateResult.reflectionScore;
			num++;
		}
		if (num <= 0)
		{
			return 0f;
		}
		return math.clamp(num2 / (float)num, 0f, 1f);
	}

	// Token: 0x06005710 RID: 22288 RVA: 0x001B24CF File Offset: 0x001B06CF
	public GStruct107 GetLastResult()
	{
		return this.LastAggregateResult;
	}

	// Token: 0x06005711 RID: 22289 RVA: 0x003E2874 File Offset: 0x003E0A74
	public override void OnUpdate(SourceContainerClass sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
	{
		if (this.Gclass1160_0.IsPositionChanged(sourceContainer.CurrentPosition, listenerPosition))
		{
			this.Bool_2 = true;
		}
		sourceContainer.CurrentPosition - listenerPosition;
		if (!this.Bool_2 && !forceUpdate)
		{
			if (this.Bool_1)
			{
				this.method_1();
			}
			return;
		}
		if (!this.Bool_1)
		{
			this.StartCalculation(listenerPosition, sourceContainer.CurrentPosition, sourceContainer.MaxDistance, sourceContainer.SqrMaxDistance);
			return;
		}
		this.Bool_2 = true;
		this.method_1();
	}

	// Token: 0x06005712 RID: 22290 RVA: 0x003E28F4 File Offset: 0x003E0AF4
	public override void OnLateUpdate()
	{
		base.OnLateUpdate();
		switch (this.EcombinedStep_0)
		{
		case GClass1134.ECombinedStep.Idle:
		case GClass1134.ECombinedStep.Complete:
			break;
		case GClass1134.ECombinedStep.DirectTestScheduled:
			this.method_1();
			if (this.JobHandle_1.IsCompleted)
			{
				this.Gclass1170_0.CompleteCalculation();
				this.Float_8 = this.Gclass1170_0.GetNormalizedPathScore();
				if (this.Float_8 <= this.Float_5)
				{
					this.LastAggregateResult = GStruct107.Clear;
					this.Bool_1 = false;
					this.EcombinedStep_0 = GClass1134.ECombinedStep.Complete;
					this.Bool_2 = false;
					return;
				}
				this.Gclass1170_0.CheckHeight = true;
				bool flag = this.Int_0 == this.Gclass1180_0.HighAudioSourcePriority;
				bool flag2 = this.Int_0 == this.Gclass1180_0.MedAudioSourcePriority;
				float qualityFactor = this.Gclass1180_0.CalculateQualityFactorSq(math.distancesq(this.Vector3_1, this.Vector3_0), this.Float_6);
				this.Bool_3 = true;
				this.Bool_4 = (flag || flag2);
				this.Bool_5 = false;
				this.JobHandle_1 = this.Gclass1170_0.StartCalculation(this.Vector3_0, this.Vector3_1, this.Float_7, qualityFactor, default(JobHandle));
				if (this.Bool_4)
				{
					this.JobHandle_2 = this.Ginterface89_1.StartCalculation(this.Vector3_0, this.Vector3_1, this.Float_7, qualityFactor, default(JobHandle));
				}
				else
				{
					this.JobHandle_2 = default(JobHandle);
				}
				this.EcombinedStep_0 = GClass1134.ECombinedStep.TDScheduled;
				this.Bool_1 = true;
				return;
			}
			break;
		case GClass1134.ECombinedStep.TDScheduled:
			if (this.Bool_4)
			{
				if (this.JobHandle_1.IsCompleted && this.JobHandle_2.IsCompleted)
				{
					this.Gclass1170_0.CompleteCalculation();
					this.Ginterface89_1.CompleteCalculation();
					this.Float_8 = this.Gclass1170_0.GetNormalizedPathScore();
					this.Float_9 = this.Ginterface89_1.GetNormalizedPathScore();
					if (this.Int_0 != this.Gclass1180_0.HighAudioSourcePriority)
					{
						if (this.Int_0 != this.Gclass1180_0.MedAudioSourcePriority)
						{
							this.LastAggregateResult = new GStruct107
							{
								reflectionScore = 0f,
								diffractionScore = this.Float_9,
								transmissionScore = this.Float_8
							};
							this.Bool_1 = false;
							this.Bool_2 = false;
							this.EcombinedStep_0 = GClass1134.ECombinedStep.Complete;
							return;
						}
					}
					if (this.Float_8 > this.Float_3 && this.Float_9 > this.Float_4)
					{
						this.Bool_5 = true;
						float qualityFactor2 = this.Gclass1180_0.CalculateQualityFactorSq(math.distancesq(this.Vector3_1, this.Vector3_0), this.Float_6);
						this.JobHandle_0 = this.Ginterface89_0.StartCalculation(this.Vector3_0, this.Vector3_1, this.Float_7, qualityFactor2, default(JobHandle));
						this.EcombinedStep_0 = GClass1134.ECombinedStep.RScheduled;
						return;
					}
					this.LastAggregateResult = new GStruct107
					{
						reflectionScore = 0f,
						diffractionScore = this.Float_9,
						transmissionScore = this.Float_8
					};
					this.Bool_1 = false;
					this.Bool_2 = false;
					this.EcombinedStep_0 = GClass1134.ECombinedStep.Complete;
					return;
				}
			}
			else if (this.JobHandle_1.IsCompleted)
			{
				this.Gclass1170_0.CompleteCalculation();
				this.Float_8 = this.Gclass1170_0.GetNormalizedPathScore();
				this.LastAggregateResult = new GStruct107
				{
					reflectionScore = 0f,
					diffractionScore = 0f,
					transmissionScore = this.Float_8
				};
				this.Bool_1 = false;
				this.Bool_2 = false;
				this.EcombinedStep_0 = GClass1134.ECombinedStep.Complete;
				return;
			}
			break;
		case GClass1134.ECombinedStep.RScheduled:
			if (this.JobHandle_0.IsCompleted)
			{
				this.Ginterface89_0.CompleteCalculation();
				this.Float_10 = this.Ginterface89_0.GetNormalizedPathScore();
				this.LastAggregateResult = new GStruct107
				{
					reflectionScore = this.Float_10,
					diffractionScore = this.Float_9,
					transmissionScore = this.Float_8
				};
				this.Bool_1 = false;
				this.Bool_2 = false;
				this.EcombinedStep_0 = GClass1134.ECombinedStep.Complete;
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06005713 RID: 22291 RVA: 0x001B24D7 File Offset: 0x001B06D7
	public override void OnDispose()
	{
		if (this.IsCalculating)
		{
			this.FinalizeAndGetAggregateResult();
		}
		this.Ginterface89_0.Dispose();
		this.Ginterface89_1.Dispose();
		this.Gclass1170_0.Dispose();
		GC.SuppressFinalize(this);
		base.OnDispose();
	}

	// Token: 0x06005714 RID: 22292 RVA: 0x001B2515 File Offset: 0x001B0715
	public override void OnReset()
	{
		this.LastAggregateResult = GStruct107.Clear;
		base.OnReset();
	}

	// Token: 0x06005715 RID: 22293 RVA: 0x003E2D1C File Offset: 0x003E0F1C
	public ~GClass1134()
	{
		base.Dispose();
	}

	// Token: 0x04004CA4 RID: 19620
	[NonSerialized]
	public float Float_2;

	// Token: 0x04004CA5 RID: 19621
	[NonSerialized]
	public LayerMask LayerMask_0;

	// Token: 0x04004CA6 RID: 19622
	[NonSerialized]
	public float Float_3;

	// Token: 0x04004CA7 RID: 19623
	[NonSerialized]
	public float Float_4;

	// Token: 0x04004CA8 RID: 19624
	[NonSerialized]
	public float Float_5 = 0.5f;

	// Token: 0x04004CA9 RID: 19625
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04004CAA RID: 19626
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04004CAB RID: 19627
	[NonSerialized]
	public float Float_6;

	// Token: 0x04004CAC RID: 19628
	[NonSerialized]
	public float Float_7;

	// Token: 0x04004CAD RID: 19629
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004CAE RID: 19630
	[NonSerialized]
	public bool Bool_2 = true;

	// Token: 0x04004CAF RID: 19631
	[NonSerialized]
	public GInterface89 Ginterface89_0;

	// Token: 0x04004CB0 RID: 19632
	[NonSerialized]
	public GInterface89 Ginterface89_1;

	// Token: 0x04004CB1 RID: 19633
	[NonSerialized]
	public GClass1170 Gclass1170_0;

	// Token: 0x04004CB2 RID: 19634
	[NonSerialized]
	public List<GInterface89> List_0;

	// Token: 0x04004CB3 RID: 19635
	[NonSerialized]
	public GClass1160 Gclass1160_0;

	// Token: 0x04004CB4 RID: 19636
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x04004CB5 RID: 19637
	[NonSerialized]
	public JobHandle JobHandle_1;

	// Token: 0x04004CB6 RID: 19638
	[NonSerialized]
	public JobHandle JobHandle_2;

	// Token: 0x04004CB7 RID: 19639
	[NonSerialized]
	public GClass1134.ECombinedStep EcombinedStep_0;

	// Token: 0x04004CB8 RID: 19640
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04004CB9 RID: 19641
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04004CBA RID: 19642
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04004CBB RID: 19643
	[NonSerialized]
	public float Float_8;

	// Token: 0x04004CBC RID: 19644
	[NonSerialized]
	public float Float_9;

	// Token: 0x04004CBD RID: 19645
	[NonSerialized]
	public float Float_10;

	// Token: 0x04004CBE RID: 19646
	[NonSerialized]
	public GClass1180 Gclass1180_0;

	// Token: 0x04004CBF RID: 19647
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004CC0 RID: 19648
	[CompilerGenerated]
	[NonSerialized]
	public GStruct107 Gstruct107_0;

	// Token: 0x0200269F RID: 9887
	public enum ECombinedStep
	{
		// Token: 0x0400E181 RID: 57729
		Idle,
		// Token: 0x0400E182 RID: 57730
		DirectTestScheduled,
		// Token: 0x0400E183 RID: 57731
		TDScheduled,
		// Token: 0x0400E184 RID: 57732
		RScheduled,
		// Token: 0x0400E185 RID: 57733
		Complete
	}
}
