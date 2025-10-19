using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Audio.AuxiliaryAudioUtils;
using Audio.Data;
using Audio.SpatialSystem.Data;
using Audio.SpatialSystem.Utils;
using Comfort.Common;
using EFT;
using EFT.DataProviding;
using JetBrains.Annotations;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000AAB RID: 2731
	public class SpatialAudioSystem : MonoBehaviourSingleton<SpatialAudioSystem>, IDisposable
	{
		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x060057F6 RID: 22518 RVA: 0x001B2CD4 File Offset: 0x001B0ED4
		public Transform Transform_0
		{
			get
			{
				if (this.transform_0 == null)
				{
					this.transform_0 = this.method_31();
				}
				return this.transform_0;
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x060057F7 RID: 22519 RVA: 0x001B2CF6 File Offset: 0x001B0EF6
		public bool Boolean_0
		{
			get
			{
				return SpatialAudioSystem.Initialized && this.list_1.Count > 0 && this.ListenerCurrentRoom.IsValid && this.Transform_0 != null && GamePlayerOwner.MyPlayer != null;
			}
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x060057F8 RID: 22520 RVA: 0x001B2D35 File Offset: 0x001B0F35
		public ISpatialAudioRoom ListenerCurrentRoom
		{
			get
			{
				GClass1122 gclass = this.gclass1122_0;
				if (gclass == null)
				{
					return null;
				}
				return gclass.ListenerCurrentRoom;
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x060057F9 RID: 22521 RVA: 0x001B2D48 File Offset: 0x001B0F48
		public int ListenerCurrentOutdoorRoomID
		{
			get
			{
				return this.gclass1122_0.ListenerCurrentOutdoorRoomID;
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x060057FA RID: 22522 RVA: 0x003E5758 File Offset: 0x003E3958
		public uint PropagationDepth
		{
			get
			{
				GClass1138 gclass;
				if (!GClass3670.TryGetData<GClass1138>(out gclass))
				{
					return 4U;
				}
				return (uint)this._locationInfo.bakeSettings.maxDepthIndoorToIndoor;
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x060057FB RID: 22523 RVA: 0x001B2D55 File Offset: 0x001B0F55
		public SpatialAudioLocationInfo LocationInfo
		{
			get
			{
				return this._locationInfo;
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x060057FC RID: 22524 RVA: 0x001B2D5D File Offset: 0x001B0F5D
		// (set) Token: 0x060057FD RID: 22525 RVA: 0x001B2D64 File Offset: 0x001B0F64
		public static bool Initialized { get; set; }

		// Token: 0x060057FE RID: 22526 RVA: 0x003E5780 File Offset: 0x003E3980
		public Task Initialize(CancellationToken token, IProgress<float> progress = null)
		{
			SpatialAudioSystem.Struct210 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.spatialAudioSystem_0 = this;
			@struct.token = token;
			@struct.progress = progress;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SpatialAudioSystem.Struct210>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060057FF RID: 22527 RVA: 0x003E57D4 File Offset: 0x003E39D4
		public void method_0()
		{
			GClass1706 instance = Singleton<GClass1706>.Instance;
			if (((instance != null) ? instance.AudioSettings : null) != null)
			{
				GClass1096 audioSettings = Singleton<GClass1706>.Instance.AudioSettings;
				this.OcclusionSettings.Apply(audioSettings.OcclusionSettings.locationOcclusionSettings);
				BetterAudio betterAudio;
				if (MonoBehaviourSingleton<BetterAudio>.Exist(out betterAudio))
				{
					betterAudio.ApplySpatialSettingsFromBackend(audioSettings.OcclusionSettings);
				}
			}
		}

		// Token: 0x06005800 RID: 22528 RVA: 0x001B2D6C File Offset: 0x001B0F6C
		public void method_1()
		{
			this.method_2<GClass1129>();
			this.method_2<GClass1134>();
		}

		// Token: 0x06005801 RID: 22529 RVA: 0x003E582C File Offset: 0x003E3A2C
		public void method_2<T>() where T : GClass1128
		{
			T t = this.gclass1164_0.WithdrawCalculator<T>();
			t.WarmUp();
			this.gclass1164_0.ReturnCalculator<T>(t);
		}

		// Token: 0x06005802 RID: 22530 RVA: 0x003E585C File Offset: 0x003E3A5C
		public string method_3()
		{
			EAudioQuality qualityByLogicCores = GClass2313.GetQualityByLogicCores();
			int processorCount = SystemInfo.processorCount;
			switch (qualityByLogicCores)
			{
			case EAudioQuality.High:
				return string.Format("high {0}", processorCount);
			case EAudioQuality.Medium:
				return string.Format("medium {0}", processorCount);
			}
			return string.Format("low {0}", processorCount);
		}

		// Token: 0x06005803 RID: 22531 RVA: 0x001B2D7A File Offset: 0x001B0F7A
		public TCalculator WithdrawCalculator<TCalculator>()
		{
			return this.gclass1164_0.WithdrawCalculator<TCalculator>();
		}

		// Token: 0x06005804 RID: 22532 RVA: 0x001B2D87 File Offset: 0x001B0F87
		public void ReturnCalculator<TCalculator>(TCalculator calculator)
		{
			this.gclass1164_0.ReturnCalculator<TCalculator>(calculator);
		}

		// Token: 0x06005805 RID: 22533 RVA: 0x001B2D95 File Offset: 0x001B0F95
		public void method_4()
		{
			Singleton<GameWorld>.Instance.AfterGameStarted -= this.method_4;
			GClass3670.GetData<GClass1138>().UpdateInitialPortalsData();
		}

		// Token: 0x06005806 RID: 22534 RVA: 0x001B2DB7 File Offset: 0x001B0FB7
		public void method_5(Task loadTask, IProgress<float> progress)
		{
			this.method_8();
			this.coroutine_0 = base.StartCoroutine(this.method_6(loadTask, progress));
		}

		// Token: 0x06005807 RID: 22535 RVA: 0x001B2DD3 File Offset: 0x001B0FD3
		public IEnumerator method_6(Task loadTask, IProgress<float> progress)
		{
			while (!loadTask.IsCompleted)
			{
				if (loadTask.IsFaulted || loadTask.IsCanceled)
				{
					yield break;
				}
				progress.Report(this.method_7());
				yield return null;
			}
			yield break;
		}

		// Token: 0x06005808 RID: 22536 RVA: 0x003E58BC File Offset: 0x003E3ABC
		public float method_7()
		{
			GClass1138 data = GClass3670.GetData<GClass1138>();
			float num = (float)data.RelevantRoomPairsByRoomID.Count / this._locationInfo.roomsCount;
			float num2 = (float)data.RoomPairsByID.Count / this._locationInfo.roomPairsCount;
			float num3 = (float)data.RoutesDataCount / this._locationInfo.roomPairsCount;
			return Mathf.Clamp01((num + num2 + num3) / 3f);
		}

		// Token: 0x06005809 RID: 22537 RVA: 0x001B2DF0 File Offset: 0x001B0FF0
		public void method_8()
		{
			if (this.coroutine_0 == null)
			{
				return;
			}
			base.StopCoroutine(this.coroutine_0);
			this.coroutine_0 = null;
		}

		// Token: 0x0600580A RID: 22538 RVA: 0x001B2E0E File Offset: 0x001B100E
		public void method_9()
		{
			GClass3670.CreateData<GClass1138>(EDataLifeTime.Raid);
			GClass3670.CreateData<GClass1173>(EDataLifeTime.Raid);
		}

		// Token: 0x0600580B RID: 22539 RVA: 0x003E592C File Offset: 0x003E3B2C
		public void method_10(GClass3568 stateChangedEvent)
		{
			GClass1138 data = GClass3670.GetData<GClass1138>();
			if (stateChangedEvent.PortalState == BaseSpatialAudioPortal.PortalState.Open || stateChangedEvent.PortalState == BaseSpatialAudioPortal.PortalState.Closed)
			{
				data.UpdatePortalData(stateChangedEvent.PortalID, stateChangedEvent.PortalState, stateChangedEvent.ClosureLevel, stateChangedEvent.Depth, stateChangedEvent.TraversalCost);
			}
		}

		// Token: 0x0600580C RID: 22540 RVA: 0x003E5974 File Offset: 0x003E3B74
		public static SpatialAudioSystem CreateSpatialAudioSystem(Transform parentTransform = null)
		{
			GameObject gameObject = new GameObject("SpatialAudioSystem");
			gameObject.transform.SetParent(parentTransform);
			SpatialAudioSystem spatialAudioSystem = gameObject.AddComponent<SpatialAudioSystem>();
			Singleton<SpatialAudioSystem>.Create(spatialAudioSystem);
			SpatialAudioLocationInfo locationInfo = Resources.Load<SpatialAudioLocationInfo>("SpatialAudioLocationInfo/empty_info");
			spatialAudioSystem._locationInfo = locationInfo;
			GClass722.Instance.LogError("New spatial system created, some modules may not work properly!", Array.Empty<object>());
			return spatialAudioSystem;
		}

		// Token: 0x0600580D RID: 22541 RVA: 0x001B2E1E File Offset: 0x001B101E
		public static void smethod_0(bool newSystemEnabled = true)
		{
			MonoBehaviourSingleton<BetterAudio>.Instance.Master.SetFloat("GunsLowPassFilter", newSystemEnabled ? 22000f : 900f);
		}

		// Token: 0x0600580E RID: 22542 RVA: 0x001B2E44 File Offset: 0x001B1044
		public bool TryGetPlayerAudioContainer(int playerID, out SourceContainerClass container)
		{
			return this.dictionary_3.TryGetValue(playerID, out container);
		}

		// Token: 0x0600580F RID: 22543 RVA: 0x003E59C8 File Offset: 0x003E3BC8
		public int ProcessSourceOcclusion([NotNull] IPlayer player, [NotNull] BetterSource source, bool allowedLimiter = false)
		{
			int id = player.Id;
			if (!this.dictionary_2.ContainsValue(player))
			{
				player.OnIPlayerDeadOrUnspawn += this.method_14;
			}
			this.dictionary_2[player.Id] = player;
			SourceContainerClass container;
			if (this.dictionary_3.TryGetValue(id, out container))
			{
				container.AddSource(source, allowedLimiter);
				this.dictionary_4[id].UpdateOcclusionEffects(true);
			}
			else
			{
				Transform spine = player.PlayerBones.Spine1;
				container = this.gclass1173_0.GetContainer(spine, EOcclusionTest.Combined);
				container.AddSource(source, allowedLimiter);
				GClass1126 gclass = new GClass1126(this.gclass1180_0, container, this.Transform_0, GClass722.Instance);
				this.dictionary_4[id] = gclass;
				if (gclass.Priority == EAudioSourcePriority.OutOfRange)
				{
					this.list_2.Add(gclass);
				}
				else
				{
					this.list_1.Add(gclass);
				}
				this.dictionary_1[container.ID] = gclass;
				this.dictionary_0[container.ID] = container;
				gclass.UpdateOcclusionEffects(true);
				this.dictionary_3.Add(id, container);
				if (allowedLimiter)
				{
					this.gclass2585_0.RegisterPlayer(player, true);
				}
			}
			return container.ID;
		}

		// Token: 0x06005810 RID: 22544 RVA: 0x003E5AF4 File Offset: 0x003E3CF4
		public int ProcessSourceOcclusion([NotNull] GameObject go, [NotNull] BetterSource source, EOcclusionTest occlusionTest = EOcclusionTest.Regular, float emptyContainerLifeTimeMS = 30000f, Vector3 positionOffset = default(Vector3), bool staticPosition = false)
		{
			if (go == null)
			{
				GClass722.Instance.LogError("GO can't be null, can't start occlusion process", Array.Empty<object>());
				return -1;
			}
			if (source == null)
			{
				GClass722.Instance.LogError("Audio source can't be null, can't start occlusion process", Array.Empty<object>());
				return -1;
			}
			if (occlusionTest == EOcclusionTest.None)
			{
				return -1;
			}
			int instanceID = go.GetInstanceID();
			SourceContainerClass container;
			if (this.dictionary_6.TryGetValue(instanceID, out container))
			{
				this.method_11(container, source, positionOffset);
			}
			else
			{
				container = this.gclass1173_0.GetContainer(go.transform, occlusionTest);
				this.method_11(container, source, positionOffset);
				GClass1126 gclass = new GClass1126(this.gclass1180_0, container, this.Transform_0, GClass722.Instance);
				this.dictionary_5[instanceID] = gclass;
				if (gclass.Priority == EAudioSourcePriority.OutOfRange)
				{
					this.list_2.Add(gclass);
				}
				else
				{
					this.list_1.Insert(this.method_12(), gclass);
				}
				this.dictionary_1[container.ID] = gclass;
				this.dictionary_6[instanceID] = container;
				if (!staticPosition)
				{
					this.list_0.Add(container);
					this.dictionary_0[container.ID] = container;
				}
			}
			this.dictionary_5[instanceID].ForceUpdate();
			this.dictionary_5[instanceID].UpdateOcclusionEffects(true);
			this.dictionary_7[container.ID] = instanceID;
			container.OnContainerEmpty -= this.method_13;
			container.OnContainerEmpty += this.method_13;
			return container.ID;
		}

		// Token: 0x06005811 RID: 22545 RVA: 0x001B2E53 File Offset: 0x001B1053
		public void UnregisterContainer(int containerID)
		{
			this.method_13(containerID);
		}

		// Token: 0x06005812 RID: 22546 RVA: 0x001B2E5C File Offset: 0x001B105C
		public void method_11(SourceContainerClass container, BetterSource newSource, Vector3 posOffset)
		{
			container.SetPositionOffset(posOffset);
			container.AddSource(newSource, false);
			this.method_30(container);
		}

		// Token: 0x06005813 RID: 22547 RVA: 0x003E5C74 File Offset: 0x003E3E74
		public int method_12()
		{
			int count = this.list_1.Count;
			int num = (count == 0) ? 0 : (this.int_0 + 1);
			if (num > count)
			{
				num = count - 1;
			}
			return num;
		}

		// Token: 0x06005814 RID: 22548 RVA: 0x003E5CA8 File Offset: 0x003E3EA8
		public void method_13(int containerID)
		{
			int key;
			if (!this.dictionary_7.TryGetValue(containerID, out key))
			{
				return;
			}
			this.dictionary_7.Remove(containerID);
			SourceContainerClass sourceContainerClass;
			if (this.dictionary_6.TryGetValue(key, out sourceContainerClass))
			{
				sourceContainerClass.OnContainerEmpty -= this.method_13;
				this.dictionary_6.Remove(key);
				this.method_27(sourceContainerClass);
			}
			GClass1126 gclass;
			if (this.dictionary_5.TryGetValue(key, out gclass))
			{
				if (gclass != null)
				{
					gclass.Dispose();
				}
				this.list_1.Remove(gclass);
				this.list_2.Remove(gclass);
				this.dictionary_5.Remove(key);
				this.dictionary_1.Remove(containerID);
			}
		}

		// Token: 0x06005815 RID: 22549 RVA: 0x003E5D58 File Offset: 0x003E3F58
		public void PauseContainerUpdate(int containerID)
		{
			SourceContainerClass sourceContainerClass;
			if (this.dictionary_10.TryGetValue(containerID, out sourceContainerClass))
			{
				return;
			}
			SourceContainerClass sourceContainerClass2;
			if (this.dictionary_0.TryGetValue(containerID, out sourceContainerClass2) && sourceContainerClass2.IsValid)
			{
				this.dictionary_10[containerID] = sourceContainerClass2;
				this.list_0.Remove(sourceContainerClass2);
				GClass1126 gclass;
				if (this.dictionary_1.TryGetValue(containerID, out gclass) && gclass.IsValid)
				{
					gclass.ForceUpdate();
					gclass.ManualLateUpdate();
					this.dictionary_9[containerID] = gclass;
					this.list_1.Remove(gclass);
					this.list_2.Remove(gclass);
				}
				return;
			}
		}

		// Token: 0x06005816 RID: 22550 RVA: 0x003E5DF4 File Offset: 0x003E3FF4
		public void ResumeContainerUpdate(int containerID)
		{
			SourceContainerClass item;
			if (this.dictionary_10.TryGetValue(containerID, out item))
			{
				this.list_0.Add(item);
				this.dictionary_10.Remove(containerID);
				GClass1126 gclass;
				if (this.dictionary_9.TryGetValue(containerID, out gclass))
				{
					gclass.ForceUpdate();
					gclass.ManualLateUpdate();
					this.list_2.Remove(gclass);
					this.list_1.Add(gclass);
					this.dictionary_9.Remove(containerID);
				}
				return;
			}
		}

		// Token: 0x06005817 RID: 22551 RVA: 0x003E5E70 File Offset: 0x003E4070
		public void method_14(IPlayer player)
		{
			player.OnIPlayerDeadOrUnspawn -= this.method_14;
			int id = player.Id;
			this.method_16(id);
			this.dictionary_8[id] = base.StartCoroutine(this.method_15(player));
		}

		// Token: 0x06005818 RID: 22552 RVA: 0x001B2E74 File Offset: 0x001B1074
		public IEnumerator method_15(IPlayer player)
		{
			SpatialAudioSystem.Class792 @class = new SpatialAudioSystem.Class792(0);
			@class.spatialAudioSystem_0 = this;
			@class.player = player;
			return @class;
		}

		// Token: 0x06005819 RID: 22553 RVA: 0x003E5EB8 File Offset: 0x003E40B8
		public void method_16(int playerID)
		{
			Coroutine coroutine;
			if (this.dictionary_8.TryGetValue(playerID, out coroutine) && coroutine != null)
			{
				base.StopCoroutine(coroutine);
			}
		}

		// Token: 0x0600581A RID: 22554 RVA: 0x001B2E8A File Offset: 0x001B108A
		public int ProcessSourceOcclusion([NotNull] BetterSource source, EOcclusionTest test, Vector3 positionShift = default(Vector3))
		{
			if (test == EOcclusionTest.None)
			{
				return -1;
			}
			if (test != EOcclusionTest.OneShotPropagation)
			{
				if (test != EOcclusionTest.OneShotFullOcclusion)
				{
					if (test != EOcclusionTest.Fast)
					{
						return this.method_20(source, test);
					}
					return this.method_17(source, test);
				}
			}
			return this.method_19(source, test, positionShift);
		}

		// Token: 0x0600581B RID: 22555 RVA: 0x001B2EBA File Offset: 0x001B10BA
		public void ProcessInteractiveObjectOcclusion(string targetID, BetterSource source, Vector3 position, EOcclusionTest test)
		{
			this.gclass1140_0.CheckOcclusion(targetID, source, position, test);
		}

		// Token: 0x0600581C RID: 22556 RVA: 0x003E5EE0 File Offset: 0x003E40E0
		public int method_17([NotNull] BetterSource source, EOcclusionTest test = EOcclusionTest.Fast)
		{
			SourceContainerClass container = this.gclass1173_0.GetContainer(source.transform, test);
			container.AddSource(source, false);
			this.method_30(container);
			this.ginterface87_0.SetAudioSourceContainer(container);
			this.ginterface87_0.UpdateOcclusionEffects(container, true);
			this.list_0.Add(container);
			this.dictionary_0[container.ID] = container;
			return container.ID;
		}

		// Token: 0x0600581D RID: 22557 RVA: 0x001B2ECD File Offset: 0x001B10CD
		public void method_18()
		{
			this.gclass1141_0 = GClass1141.Create(this.transform_0, EOcclusionTest.OneShotPropagation, GClass722.Instance);
		}

		// Token: 0x0600581E RID: 22558 RVA: 0x003E5F4C File Offset: 0x003E414C
		public int method_19([NotNull] BetterSource source, EOcclusionTest test = EOcclusionTest.Fast, Vector3 positionShift = default(Vector3))
		{
			SourceContainerClass container = this.gclass1173_0.GetContainer(source.transform, test);
			container.UseQualityCompression = source.SpatialSettings.useQualityCompression;
			container.MaxOcclusionQualityFactor = source.SpatialSettings.maxQualityFactor;
			container.AddSource(source, false);
			container.SetPositionOffset(positionShift);
			this.method_30(container);
			this.gclass1141_0.SetAudioSourceContainer(container);
			this.list_0.Add(container);
			this.dictionary_0[container.ID] = container;
			return container.ID;
		}

		// Token: 0x0600581F RID: 22559 RVA: 0x003E5FD4 File Offset: 0x003E41D4
		public int method_20([NotNull] BetterSource source, EOcclusionTest test)
		{
			SourceContainerClass container = this.gclass1173_0.GetContainer(source.transform, test);
			container.AddSource(source, false);
			this.method_30(container);
			GClass1126 gclass = new GClass1126(this.gclass1180_0, container, this.Transform_0, GClass722.Instance);
			if (gclass.Priority == EAudioSourcePriority.OutOfRange)
			{
				this.list_2.Add(gclass);
			}
			else
			{
				this.list_1.Add(gclass);
			}
			this.dictionary_1[container.ID] = gclass;
			gclass.UpdateOcclusionEffects(true);
			this.list_0.Add(container);
			this.dictionary_0[container.ID] = container;
			return container.ID;
		}

		// Token: 0x06005820 RID: 22560 RVA: 0x001B2EE6 File Offset: 0x001B10E6
		public void AddPlayerCurrentRoom(SpatialAudioRoom room, IPlayer player)
		{
			GClass1122 gclass = this.gclass1122_0;
			if (gclass != null)
			{
				gclass.AddPlayerCurrentRoom(room, player);
			}
			this.method_21(room, player.Id);
		}

		// Token: 0x06005821 RID: 22561 RVA: 0x003E607C File Offset: 0x003E427C
		public void method_21(SpatialAudioRoom newRoom, int playerId)
		{
			SourceContainerClass sourceContainerClass;
			if (!this.dictionary_3.TryGetValue(playerId, out sourceContainerClass))
			{
				return;
			}
			if (sourceContainerClass.CurrentAudioRoom.ID == newRoom.ID)
			{
				return;
			}
			sourceContainerClass.CurrentAudioRoom = newRoom;
			GClass1126 gclass;
			if (this.dictionary_4.TryGetValue(playerId, out gclass))
			{
				gclass.UpdateOcclusionEffects(true);
			}
		}

		// Token: 0x06005822 RID: 22562 RVA: 0x001B2F08 File Offset: 0x001B1108
		public void RemovePlayerCurrentRoom(SpatialAudioRoom room, IPlayer player)
		{
			GClass1122 gclass = this.gclass1122_0;
			if (gclass == null)
			{
				return;
			}
			gclass.RemovePlayerCurrentRoom(room, player);
		}

		// Token: 0x06005823 RID: 22563 RVA: 0x001B2F1C File Offset: 0x001B111C
		public bool IsSourceInListenerRoom(SourceContainerClass sourceContainer)
		{
			return sourceContainer.CurrentAudioRoom.ID == this.ListenerCurrentRoom.ID;
		}

		// Token: 0x06005824 RID: 22564 RVA: 0x001B2F36 File Offset: 0x001B1136
		public bool IsSourceAndListenerOutdoor(ISpatialAudioRoom sourceRoom)
		{
			return this.ListenerCurrentRoom.IsOutdoor && sourceRoom.IsOutdoor;
		}

		// Token: 0x06005825 RID: 22565 RVA: 0x001B2F4D File Offset: 0x001B114D
		public bool IsSourceAndListenerInCommonOutdoor(ISpatialAudioRoom sourceRoom)
		{
			return this.ListenerCurrentRoom.Type == EAudioRoomTypeMask.OutdoorCommon && sourceRoom.Type == EAudioRoomTypeMask.OutdoorCommon;
		}

		// Token: 0x06005826 RID: 22566 RVA: 0x001B2F6A File Offset: 0x001B116A
		public bool IsSourceAndListenerInDiffEnvironment(ISpatialAudioRoom sourceRoom)
		{
			return this.ListenerCurrentRoom.IsOutdoor != sourceRoom.IsOutdoor;
		}

		// Token: 0x06005827 RID: 22567 RVA: 0x001B2F82 File Offset: 0x001B1182
		public float GetEnvironmentFactor(ISpatialAudioRoom sourceRoom, AudioGroupOcclusionSettings settings)
		{
			if (!this.IsSourceAndListenerInDiffEnvironment(sourceRoom))
			{
				return 1f;
			}
			if (!this.ListenerCurrentRoom.IsOutdoor)
			{
				return settings.indoorToOutdoorFactor;
			}
			return settings.outdoorToIndoorFactor;
		}

		// Token: 0x06005828 RID: 22568 RVA: 0x003E60CC File Offset: 0x003E42CC
		public float GetIsolationFactor(ISpatialAudioRoom sourceRoom)
		{
			if (!sourceRoom.IsValid || !this.ListenerCurrentRoom.IsValid)
			{
				return 0f;
			}
			if (sourceRoom.ID == this.ListenerCurrentRoom.ID)
			{
				return 0f;
			}
			if (!sourceRoom.IsIsolated && !this.ListenerCurrentRoom.IsIsolated)
			{
				return 0f;
			}
			RoomPair roomPair;
			if (!this.TryGetMatchingRoomPair(sourceRoom, out roomPair))
			{
				return 1f;
			}
			return Mathf.Clamp01((float)roomPair.ShortestRouteLength / this.PropagationDepth);
		}

		// Token: 0x06005829 RID: 22569 RVA: 0x003E6150 File Offset: 0x003E4350
		public bool IsListenerAndSourceInSameRoom(ISpatialAudioRoom sourceRoom, EAudioRoomTypeMask roomMask)
		{
			ISpatialAudioRoom listenerCurrentRoom = this.ListenerCurrentRoom;
			return sourceRoom.IsValid && listenerCurrentRoom.IsValid && sourceRoom.ID == listenerCurrentRoom.ID && (sourceRoom.Type & roomMask) > EAudioRoomTypeMask.None;
		}

		// Token: 0x0600582A RID: 22570 RVA: 0x001B2FAD File Offset: 0x001B11AD
		public bool TryGetMatchingRoomPair(ISpatialAudioRoom emitterRoom, out RoomPair roomPair, out bool isReversed)
		{
			return this.gclass1122_0.TryGetMatchingRoomPair(emitterRoom, this.ListenerCurrentRoom, out roomPair, out isReversed);
		}

		// Token: 0x0600582B RID: 22571 RVA: 0x003E6194 File Offset: 0x003E4394
		public bool TryGetMatchingRoomPair(ISpatialAudioRoom emitterRoom, out RoomPair roomPair)
		{
			bool flag;
			return this.TryGetMatchingRoomPair(emitterRoom, out roomPair, out flag);
		}

		// Token: 0x0600582C RID: 22572 RVA: 0x003E61AC File Offset: 0x003E43AC
		public void Update()
		{
			GClass1138 gclass;
			if (GClass3670.TryGetData<GClass1138>(out gclass) && gclass.HasPendingPortalUpdates)
			{
				gclass.SwapPortalBuffers();
			}
			if (SpatialAudioSystem.Initialized)
			{
				this.gclass1141_0.ManualUpdate();
			}
			this.method_35();
			if (!this.Boolean_0)
			{
				return;
			}
			this.method_24();
			this.method_25();
		}

		// Token: 0x0600582D RID: 22573 RVA: 0x001B2FC3 File Offset: 0x001B11C3
		public int method_22()
		{
			return Mathf.Min(this.int_0 + 1, this.list_1.Count);
		}

		// Token: 0x0600582E RID: 22574 RVA: 0x001B2FDD File Offset: 0x001B11DD
		public void method_23()
		{
			this.int_0++;
			if (this.int_0 >= this.list_1.Count)
			{
				this.int_0 = 0;
			}
		}

		// Token: 0x0600582F RID: 22575 RVA: 0x003E6200 File Offset: 0x003E4400
		public void LateUpdate()
		{
			if (SpatialAudioSystem.Initialized)
			{
				this.gclass1141_0.ManualLateUpdate();
			}
			if (!this.Boolean_0)
			{
				return;
			}
			this.method_26();
			if (!this.ListenerCurrentRoom.IsValid)
			{
				if (this.gclass1126_0 != null)
				{
					this.gclass1126_0.ManualLateUpdate();
					this.gclass1126_0.UpdateOcclusionEffects(false);
					this.gclass1126_0 = null;
					this.method_23();
				}
				return;
			}
			this.method_29();
			if (this.gclass1126_0 != null)
			{
				this.gclass1126_0.ManualLateUpdate();
				this.gclass1126_0.UpdateOcclusionEffects(false);
				this.gclass1126_0 = null;
				this.method_23();
			}
			this.gclass1164_0.UpdatePendingCalculators(this.poolsConfig.pendingCompleteCalculatorsCount);
		}

		// Token: 0x06005830 RID: 22576 RVA: 0x003E62B0 File Offset: 0x003E44B0
		public void method_24()
		{
			for (int i = this.method_22() - 1; i >= this.int_0; i--)
			{
				GClass1126 gclass = this.list_1[i];
				if (!gclass.IsValid)
				{
					gclass.Dispose();
					this.list_1.RemoveAt(i);
					if (i < this.int_0)
					{
						this.int_0--;
					}
				}
			}
			if (this.Transform_0 != null)
			{
				return;
			}
			this.method_33();
		}

		// Token: 0x06005831 RID: 22577 RVA: 0x003E6328 File Offset: 0x003E4528
		public void method_25()
		{
			if (this.list_1.Count == 0)
			{
				return;
			}
			int num = this.list_1.Count;
			for (int i = 0; i < num; i++)
			{
				int num2 = (this.int_0 + i) % num;
				GClass1126 gclass = this.list_1[num2];
				gclass.UpdatePriority();
				if (gclass.Priority == EAudioSourcePriority.OutOfRange)
				{
					this.list_1.RemoveAt(num2);
					this.list_2.Add(gclass);
					if (num2 < this.int_0)
					{
						this.int_0--;
					}
					num--;
					i--;
				}
				else
				{
					if (gclass.SkippedFrames >= gclass.FramesToSkip)
					{
						gclass.SkippedFrames = 0;
						this.gclass1126_0 = gclass;
						this.int_0 = num2;
						gclass.ManualUpdate();
						return;
					}
					GClass1126 gclass2 = gclass;
					int skippedFrames = gclass2.SkippedFrames;
					gclass2.SkippedFrames = skippedFrames + 1;
				}
			}
		}

		// Token: 0x06005832 RID: 22578 RVA: 0x003E63FC File Offset: 0x003E45FC
		public void method_26()
		{
			for (int i = 0; i < this.list_0.Count; i++)
			{
				SourceContainerClass sourceContainerClass = this.list_0[i];
				if (!sourceContainerClass.IsValid)
				{
					this.method_27(sourceContainerClass);
				}
			}
		}

		// Token: 0x06005833 RID: 22579 RVA: 0x001B3007 File Offset: 0x001B1207
		public void method_27(SourceContainerClass sourceContainer)
		{
			this.list_0.Remove(sourceContainer);
			this.dictionary_0.Remove(sourceContainer.ID);
			this.gclass1173_0.ReturnContainer(sourceContainer);
		}

		// Token: 0x06005834 RID: 22580 RVA: 0x003E643C File Offset: 0x003E463C
		public void method_28()
		{
			foreach (KeyValuePair<int, SourceContainerClass> keyValuePair in this.dictionary_3)
			{
				int num;
				SourceContainerClass sourceContainerClass;
				keyValuePair.Deconstruct(out num, out sourceContainerClass);
				SourceContainerClass container = sourceContainerClass;
				this.gclass1173_0.ReturnContainer(container);
			}
		}

		// Token: 0x06005835 RID: 22581 RVA: 0x003E64A4 File Offset: 0x003E46A4
		public void method_29()
		{
			foreach (KeyValuePair<int, SourceContainerClass> keyValuePair in this.dictionary_3)
			{
				int num;
				SourceContainerClass sourceContainerClass;
				keyValuePair.Deconstruct(out num, out sourceContainerClass);
				int playerId = num;
				SourceContainerClass sourceContainerClass2 = sourceContainerClass;
				ISpatialAudioRoom otherPlayerCurrentRoom = this.gclass1122_0.GetOtherPlayerCurrentRoom(playerId);
				sourceContainerClass2.CurrentAudioRoom = otherPlayerCurrentRoom;
			}
			foreach (SourceContainerClass sourceContainer in this.list_0)
			{
				this.method_30(sourceContainer);
			}
		}

		// Token: 0x06005836 RID: 22582 RVA: 0x003E655C File Offset: 0x003E475C
		public void method_30(SourceContainerClass sourceContainer)
		{
			bool flag = GClass940.IsPositionIdentical(sourceContainer.CurrentPosition, sourceContainer.GetCachedPosition(), 1.1754944E-38f);
			Bounds sourceBounds = sourceContainer.SourceBounds;
			if (!sourceContainer.CurrentAudioRoom.IsValid)
			{
				if (!flag)
				{
					sourceContainer.UpdateCachedPosition();
				}
			}
			else
			{
				if (flag)
				{
					return;
				}
				sourceContainer.UpdateCachedPosition();
			}
			sourceContainer.CurrentAudioRoom = this.gclass1122_0.FindActualCurrentRoom(sourceContainer.CurrentAudioRoom, sourceBounds);
		}

		// Token: 0x06005837 RID: 22583 RVA: 0x001B3034 File Offset: 0x001B1234
		public Transform method_31()
		{
			if (!Singleton<AudioListenerConsistencyManager>.Instantiated)
			{
				return null;
			}
			return Singleton<AudioListenerConsistencyManager>.Instance.transform;
		}

		// Token: 0x06005838 RID: 22584 RVA: 0x001B3049 File Offset: 0x001B1249
		public override void OnDestroy()
		{
			this.Dispose();
			base.OnDestroy();
		}

		// Token: 0x06005839 RID: 22585 RVA: 0x003E65C4 File Offset: 0x003E47C4
		public void Dispose()
		{
			if (SpatialAudioSystem.Initialized && !this.bool_0)
			{
				this.bool_0 = true;
				if (Singleton<GameWorld>.Instantiated)
				{
					Singleton<GameWorld>.Instance.AfterGameStarted -= this.method_4;
				}
				SpatialAudioSystem.Initialized = false;
				this.method_8();
				Action action = this.action_0;
				if (action != null)
				{
					action();
				}
				this.action_0 = null;
				foreach (KeyValuePair<int, IPlayer> keyValuePair in this.dictionary_2)
				{
					int num;
					IPlayer player;
					keyValuePair.Deconstruct(out num, out player);
					IPlayer player2 = player;
					if (player2 != null)
					{
						player2.OnIPlayerDeadOrUnspawn -= this.method_14;
					}
				}
				this.method_32();
				this.dictionary_2.Clear();
				this.method_33();
				for (int i = 0; i < this.list_0.Count; i++)
				{
					SourceContainerClass sourceContainer = this.list_0[i];
					this.method_27(sourceContainer);
				}
				this.method_28();
				this.dictionary_4.Clear();
				this.list_0.Clear();
				this.dictionary_3.Clear();
				GClass1122 gclass = this.gclass1122_0;
				if (gclass != null)
				{
					gclass.Clear();
				}
				this.gclass1122_0 = null;
				this.ginterface87_0 = null;
				this.int_0 = 0;
				GClass950.Clear();
				GClass2585 gclass2 = this.gclass2585_0;
				if (gclass2 != null)
				{
					gclass2.Dispose();
				}
				GClass1140 gclass3 = this.gclass1140_0;
				if (gclass3 != null)
				{
					gclass3.Dispose();
				}
				GClass1141 gclass4 = this.gclass1141_0;
				if (gclass4 != null)
				{
					gclass4.Dispose();
				}
				this.gclass1164_0.DisposePools();
				GClass1138 gclass5;
				if (GClass3670.TryGetData<GClass1138>(out gclass5))
				{
					try
					{
						GClass1139 gclass6 = this.gclass1139_0;
						if (gclass6 != null)
						{
							gclass6.StopLoadCoroutine();
						}
					}
					catch (Exception arg)
					{
						GClass722.Instance.LogWarn(string.Format("Failed to stop spatial audio data loader coroutine: {0}", arg), Array.Empty<object>());
					}
					gclass5.Dispose();
				}
				return;
			}
		}

		// Token: 0x0600583A RID: 22586 RVA: 0x003E67B8 File Offset: 0x003E49B8
		public void method_32()
		{
			foreach (KeyValuePair<int, Coroutine> keyValuePair in this.dictionary_8)
			{
				int num;
				Coroutine coroutine;
				keyValuePair.Deconstruct(out num, out coroutine);
				int playerID = num;
				this.method_16(playerID);
			}
			this.dictionary_8.Clear();
		}

		// Token: 0x0600583B RID: 22587 RVA: 0x003E6824 File Offset: 0x003E4A24
		public void method_33()
		{
			foreach (GClass1126 gclass in this.list_1)
			{
				gclass.Dispose();
			}
			this.list_1.Clear();
			foreach (GClass1126 gclass2 in this.list_2)
			{
				gclass2.Dispose();
			}
			this.list_2.Clear();
		}

		// Token: 0x0600583C RID: 22588 RVA: 0x003E68CC File Offset: 0x003E4ACC
		public void method_34()
		{
			for (int i = this.list_2.Count - 1; i >= 0; i--)
			{
				GClass1126 gclass = this.list_2[i];
				if (!gclass.IsValid)
				{
					gclass.Dispose();
					this.list_2.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600583D RID: 22589 RVA: 0x003E6918 File Offset: 0x003E4B18
		public void method_35()
		{
			this.method_34();
			for (int i = this.list_2.Count - 1; i >= 0; i--)
			{
				GClass1126 gclass = this.list_2[i];
				gclass.UpdatePriority();
				if (gclass.Priority != EAudioSourcePriority.OutOfRange)
				{
					this.list_2.RemoveAt(i);
					this.list_1.Insert(this.method_12(), gclass);
				}
			}
		}

		// Token: 0x04004D26 RID: 19750
		private const uint uint_0 = 4U;

		// Token: 0x04004D27 RID: 19751
		private const byte byte_0 = 1;

		// Token: 0x04004D28 RID: 19752
		public SpatialAudioPoolsConfig poolsConfig;

		// Token: 0x04004D29 RID: 19753
		public AudioOcclusionSettings OcclusionSettings;

		// Token: 0x04004D2A RID: 19754
		[SerializeField]
		private SpatialAudioLocationInfo _locationInfo;

		// Token: 0x04004D2B RID: 19755
		private readonly List<SourceContainerClass> list_0 = new List<SourceContainerClass>();

		// Token: 0x04004D2C RID: 19756
		private readonly Dictionary<int, SourceContainerClass> dictionary_0 = new Dictionary<int, SourceContainerClass>();

		// Token: 0x04004D2D RID: 19757
		private readonly List<GClass1126> list_1 = new List<GClass1126>();

		// Token: 0x04004D2E RID: 19758
		private readonly Dictionary<int, GClass1126> dictionary_1 = new Dictionary<int, GClass1126>();

		// Token: 0x04004D2F RID: 19759
		private readonly List<GClass1126> list_2 = new List<GClass1126>();

		// Token: 0x04004D30 RID: 19760
		private GClass1126 gclass1126_0;

		// Token: 0x04004D31 RID: 19761
		private readonly Dictionary<int, IPlayer> dictionary_2 = new Dictionary<int, IPlayer>();

		// Token: 0x04004D32 RID: 19762
		private readonly Dictionary<int, SourceContainerClass> dictionary_3 = new Dictionary<int, SourceContainerClass>();

		// Token: 0x04004D33 RID: 19763
		private readonly Dictionary<int, GClass1126> dictionary_4 = new Dictionary<int, GClass1126>();

		// Token: 0x04004D34 RID: 19764
		private readonly Dictionary<int, GClass1126> dictionary_5 = new Dictionary<int, GClass1126>();

		// Token: 0x04004D35 RID: 19765
		private readonly Dictionary<int, SourceContainerClass> dictionary_6 = new Dictionary<int, SourceContainerClass>();

		// Token: 0x04004D36 RID: 19766
		private readonly Dictionary<int, int> dictionary_7 = new Dictionary<int, int>();

		// Token: 0x04004D37 RID: 19767
		private readonly Dictionary<int, Coroutine> dictionary_8 = new Dictionary<int, Coroutine>();

		// Token: 0x04004D38 RID: 19768
		private readonly Dictionary<int, GClass1126> dictionary_9 = new Dictionary<int, GClass1126>();

		// Token: 0x04004D39 RID: 19769
		private readonly Dictionary<int, SourceContainerClass> dictionary_10 = new Dictionary<int, SourceContainerClass>();

		// Token: 0x04004D3A RID: 19770
		private GClass1164 gclass1164_0;

		// Token: 0x04004D3B RID: 19771
		private Transform transform_0;

		// Token: 0x04004D3C RID: 19772
		private GClass1122 gclass1122_0;

		// Token: 0x04004D3D RID: 19773
		private GInterface87 ginterface87_0;

		// Token: 0x04004D3E RID: 19774
		private int int_0;

		// Token: 0x04004D3F RID: 19775
		private int int_1;

		// Token: 0x04004D40 RID: 19776
		private GClass1173 gclass1173_0;

		// Token: 0x04004D41 RID: 19777
		private bool bool_0;

		// Token: 0x04004D42 RID: 19778
		private GClass1139 gclass1139_0;

		// Token: 0x04004D43 RID: 19779
		private GClass1141 gclass1141_0;

		// Token: 0x04004D44 RID: 19780
		private GClass1140 gclass1140_0;

		// Token: 0x04004D45 RID: 19781
		private readonly GClass1180 gclass1180_0 = new GClass1180(256, 128, 64);

		// Token: 0x04004D46 RID: 19782
		private GClass2585 gclass2585_0;

		// Token: 0x04004D47 RID: 19783
		private Coroutine coroutine_0;

		// Token: 0x04004D48 RID: 19784
		private Action action_0;

		// Token: 0x04004D49 RID: 19785
		[CompilerGenerated]
		private static bool bool_1;
	}
}
