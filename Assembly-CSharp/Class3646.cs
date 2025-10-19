using System;
using Audio.AmbientSubsystem;
using Audio.AmbientSubsystem.AmbientSplineEmitter;
using Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter;
using Audio.SpatialSystem;
using Audio.SpatialSystem.SpatialAudioCalculator;
using EFT.NextObservedPlayer;
using EFT.Weather;
using Koenigz.PerfectCulling.EFT;
using MultiFlare;
using RaycastJobs;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

// Token: 0x020021E3 RID: 8675
[DOTSCompilerGenerated]
public class Class3646
{
	// Token: 0x06010CAD RID: 68781 RVA: 0x00640E20 File Offset: 0x0063F020
	public static void CreateJobReflectionData()
	{
		try
		{
			IJobParallelForExtensions.EarlyJobInit<OverlapBoxJob>();
			IJobExtensions.EarlyJobInit<CullingManager.CullingJob>();
			IJobExtensions.EarlyJobInit<ObservedCullingManager.ObservedCullingJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<GrabPositionsJob>();
			IJobExtensions.EarlyJobInit<ManageFlareOverlap>();
			IJobParallelForExtensions.EarlyJobInit<PrepareGpuData>();
			IJobParallelForExtensions.EarlyJobInit<RaycastAllCommand.CreateCommandsJob>();
			IJobExtensions.EarlyJobInit<RaycastAllCommand.CombineResultsJob>();
			IJobExtensions.EarlyJobInit<RaycastAllCommand.RestoreDistancesJob>();
			IJobParallelForExtensions.EarlyJobInit<SpherecastAllCommand.CreateCommandsJob>();
			IJobExtensions.EarlyJobInit<SpherecastAllCommand.CombineResultsJob>();
			IJobExtensions.EarlyJobInit<SpherecastAllCommand.RestoreDistancesJob>();
			IJobParallelForExtensions.EarlyJobInit<PropagationJob>();
			IJobExtensions.EarlyJobInit<PropagationEffectCalculationJob>();
			IJobExtensions.EarlyJobInit<FastClearCostsJob>();
			IJobParallelForExtensions.EarlyJobInit<FindEdgeCandidatesJob>();
			IJobExtensions.EarlyJobInit<ProcessEdgeSearchHitsJob>();
			IJobExtensions.EarlyJobInit<ProcessInitialHitsJob>();
			IJobExtensions.EarlyJobInit<SelectBestEdgeJob>();
			IJobParallelForExtensions.EarlyJobInit<ValidateCandidatesJob>();
			IJobExtensions.EarlyJobInit<AggregateAndPrepareNextBatchJob>();
			IJobExtensions.EarlyJobInit<FindAndAggregateNextBatchJob>();
			IJobExtensions.EarlyJobInit<FindShortestPathJob>();
			IJobParallelForExtensions.EarlyJobInit<ProcessReflectionHitsJob>();
			IJobExtensions.EarlyJobInit<ReflectionCalculator.ClearPathPointInfosJob>();
			IJobExtensions.EarlyJobInit<AggregateResultsJob>();
			IJobExtensions.EarlyJobInit<ProcessAndAggregateJob>();
			IJobParallelForExtensions.EarlyJobInit<ProcessHitsAndCombineJob>();
			IJobParallelForExtensions.EarlyJobInit<DistanceCalculationJob>();
			IJobParallelForExtensions.EarlyJobInit<OptimalScoreCalculationJob>();
			IJobExtensions.EarlyJobInit<OptimalPortalCalculationJob>();
			IJobParallelForExtensions.EarlyJobInit<PointInSplineCheckJob>();
			IJobParallelForExtensions.EarlyJobInit<DistanceJob>();
			IJobParallelForExtensions.EarlyJobInit<TotalAttenuationCalculationJob>();
			IJobExtensions.EarlyJobInit<AverageAttenuatedDirectionCalculationJob>();
			IJobParallelForExtensions.EarlyJobInit<ClearJob>();
			IJobParallelForExtensions.EarlyJobInit<SplineTriggerChecker.DistanceCalculationJob>();
			IJobParallelForExtensions.EarlyJobInit<CullingGridContentSwitcher.DynamicVisibilityUpdateJob>();
			IJobExtensions.EarlyJobInit<CullingGridContentSwitcher.StaticVisibilityQueueUpdateJob>();
			IJobParallelForExtensions.EarlyJobInit<CullingGridContentSwitcher.StaticVisibilityTestJob>();
			IJobParallelForExtensions.EarlyJobInit<PerfectCullingCrossSceneSampler.WorkJob.PrepareVolumesJob>();
			IJobParallelForExtensions.EarlyJobInit<PerfectCullingCrossSceneSampler.WorkJob.UpdateVisibilityJob>();
			IJobParallelForExtensions.EarlyJobInit<PerfectCullingCrossSceneSampler.SnapUpdateJob>();
			IJobParallelForExtensions.EarlyJobInit<PerfectCullingCrossSceneSampler.SnapFillJob>();
			IJobExtensions.EarlyJobInit<PerfectCullingCrossSceneSampler.OverlapCellJob>();
			IJobExtensions.EarlyJobInit<PerfectCullingCrossSceneSampler.RecomputeVisibilityJob>();
			IJobExtensions.EarlyJobInit<ToDController.ComputeSphericalHarmonicsContainerJob>();
			IJobParallelForExtensions.EarlyJobInit<ObservedPlayerCommandsProcessJob>();
			IJobParallelForExtensions.EarlyJobInit<ObservedPlayerChangeModelJob>();
			IJobExtensions.EarlyJobInit<ObservedPlayerCommandsMessagePrepareJob>();
			IJobExtensions.EarlyJobInit<ObservedPlayerSnapshotMessagePrepareJob>();
		}
		catch (Exception ex)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex);
		}
	}

	// Token: 0x06010CAE RID: 68782 RVA: 0x0022E8F4 File Offset: 0x0022CAF4
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		Class3646.CreateJobReflectionData();
	}
}
