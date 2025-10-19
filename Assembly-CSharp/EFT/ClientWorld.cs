using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using ComponentAce.Compression.Libs.zlib;
using Diz.Utils;
using EFT.Interactive;
using EFT.MovingPlatforms;
using EFT.SynchronizableObjects;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200121B RID: 4635
	public class ClientWorld : World
	{
		// Token: 0x14000227 RID: 551
		// (add) Token: 0x06009178 RID: 37240 RVA: 0x004B109C File Offset: 0x004AF29C
		// (remove) Token: 0x06009179 RID: 37241 RVA: 0x004B10D4 File Offset: 0x004AF2D4
		public event Action<int, Turnable.EState> OnRpcLampStateChanged
		{
			[CompilerGenerated]
			add
			{
				Action<int, Turnable.EState> action = this.action_0;
				Action<int, Turnable.EState> action2;
				do
				{
					action2 = action;
					Action<int, Turnable.EState> value2 = (Action<int, Turnable.EState>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<int, Turnable.EState>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<int, Turnable.EState> action = this.action_0;
				Action<int, Turnable.EState> action2;
				do
				{
					action2 = action;
					Action<int, Turnable.EState> value2 = (Action<int, Turnable.EState>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<int, Turnable.EState>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000228 RID: 552
		// (add) Token: 0x0600917A RID: 37242 RVA: 0x004B110C File Offset: 0x004AF30C
		// (remove) Token: 0x0600917B RID: 37243 RVA: 0x004B1144 File Offset: 0x004AF344
		public event Action<int, Vector3> OnRpcWindowHit
		{
			[CompilerGenerated]
			add
			{
				Action<int, Vector3> action = this.action_1;
				Action<int, Vector3> action2;
				do
				{
					action2 = action;
					Action<int, Vector3> value2 = (Action<int, Vector3>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<int, Vector3>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<int, Vector3> action = this.action_1;
				Action<int, Vector3> action2;
				do
				{
					action2 = action;
					Action<int, Vector3> value2 = (Action<int, Vector3>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<int, Vector3>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x0600917C RID: 37244 RVA: 0x001D988F File Offset: 0x001D7A8F
		public ClientGameWorld ClientGameWorld_0
		{
			get
			{
				return this.clientGameWorld_0;
			}
		}

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x0600917D RID: 37245 RVA: 0x001D9897 File Offset: 0x001D7A97
		// (set) Token: 0x0600917E RID: 37246 RVA: 0x001D989F File Offset: 0x001D7A9F
		public bool WorldSpawned { get; set; }

		// Token: 0x0600917F RID: 37247 RVA: 0x001D98A8 File Offset: 0x001D7AA8
		public static ClientWorld Create(ClientGameWorld gameWorld, IDictionary<string, int> interactables)
		{
			ClientWorld clientWorld = World.smethod_0<ClientWorld>(gameWorld, interactables);
			clientWorld.clientGameWorld_0 = gameWorld;
			return clientWorld;
		}

		// Token: 0x06009180 RID: 37248 RVA: 0x001D98B8 File Offset: 0x001D7AB8
		public void method_1(ArraySegment<byte> message)
		{
			if (this.gclass2072_0.Enabled)
			{
				this.gclass2072_0.Add(message);
				return;
			}
			this.method_2(message);
		}

		// Token: 0x06009181 RID: 37249 RVA: 0x004B117C File Offset: 0x004AF37C
		public void method_2(ArraySegment<byte> message)
		{
			this.iDataReader.Reset();
			Array.Copy(message.Array, message.Offset, this.iDataReader.Buffer, 0, message.Count);
			this.gstruct164_0 = this.iDataReader.DeserializeGameWorldPacket();
			this.method_4(ref this.gstruct164_0);
			this.gstruct164_0.Dispose();
		}

		// Token: 0x06009182 RID: 37250 RVA: 0x001D98DB File Offset: 0x001D7ADB
		public void method_3()
		{
			this.gclass2072_0.Finish(new Action<ArraySegment<byte>>(this.method_2));
		}

		// Token: 0x06009183 RID: 37251 RVA: 0x004B11E4 File Offset: 0x004AF3E4
		public override void SubscribeToBorderZones(BorderZone[] zones)
		{
			for (int i = 0; i < zones.Length; i++)
			{
				zones[i].RemoveAuthority();
			}
		}

		// Token: 0x06009184 RID: 37252 RVA: 0x004B120C File Offset: 0x004AF40C
		public void method_4(ref GStruct164 gameWorldPacket)
		{
			GStruct165? interactiveObjectsStatusPacket = gameWorldPacket.InteractiveObjectsStatusPacket;
			if (interactiveObjectsStatusPacket != null)
			{
				GClass1364 reader = new GClass1364(interactiveObjectsStatusPacket.GetValueOrDefault().Segment.Array);
				this.method_6(reader);
			}
			GStruct166 valueOrDefault;
			for (GStruct166? gstruct = gameWorldPacket.UpdateExfiltrationPointPacket; gstruct != null; gstruct = valueOrDefault.GetNested<GStruct166>())
			{
				valueOrDefault = gstruct.GetValueOrDefault();
				ExfiltrationControllerClass.Instance.UpdatePoint(valueOrDefault.PointName, valueOrDefault.Command, valueOrDefault.QueuedPlayers, valueOrDefault.ItemTransferred);
			}
			GStruct167 valueOrDefault2;
			for (GStruct167? gstruct2 = gameWorldPacket.LampChangeStatePacket; gstruct2 != null; gstruct2 = valueOrDefault2.GetNested<GStruct167>())
			{
				valueOrDefault2 = gstruct2.GetValueOrDefault();
				Action<int, Turnable.EState> action = this.action_0;
				if (action != null)
				{
					action(valueOrDefault2.NetId, valueOrDefault2.State);
				}
			}
			GStruct168 valueOrDefault3;
			for (GStruct168? gstruct3 = gameWorldPacket.WindowHitPacket; gstruct3 != null; gstruct3 = valueOrDefault3.GetNested<GStruct168>())
			{
				valueOrDefault3 = gstruct3.GetValueOrDefault();
				Action<int, Vector3> action2 = this.action_1;
				if (action2 != null)
				{
					action2(valueOrDefault3.NetId, valueOrDefault3.HitPosition);
				}
			}
			List<LootSyncStruct> lootSyncPackets = gameWorldPacket.LootSyncPackets;
			if (lootSyncPackets.Count > 0)
			{
				this.method_8(lootSyncPackets);
			}
			List<AirplaneDataPacketStruct> synchronizableObjectPackets = gameWorldPacket.SynchronizableObjectPackets;
			if (synchronizableObjectPackets.Count > 0)
			{
				this.method_10(synchronizableObjectPackets);
			}
			List<RagdollPacketStruct> corpseSyncPackets = gameWorldPacket.CorpseSyncPackets;
			if (corpseSyncPackets.Count > 0)
			{
				this.method_13(corpseSyncPackets, this.clientGameWorld_0.ObservedPlayersCorpses);
			}
			List<GrenadeDataPacketStruct> grenadeSyncPackets = gameWorldPacket.GrenadeSyncPackets;
			if (grenadeSyncPackets.Count > 0)
			{
				this.method_14(grenadeSyncPackets, this.clientGameWorld_0.Grenades);
			}
			List<ArtilleryPacketStruct> artilleryShellSyncPackets = gameWorldPacket.ArtilleryShellSyncPackets;
			if (artilleryShellSyncPackets.Count > 0)
			{
				this.method_15(artilleryShellSyncPackets, Singleton<GameWorld>.Instance.ClientShellingController);
			}
			List<GStruct173> platformSyncPackets = gameWorldPacket.PlatformSyncPackets;
			if (platformSyncPackets.Count > 0)
			{
				this.method_16(platformSyncPackets, this.clientGameWorld_0.PlatformAdapters);
			}
			List<GStruct174> borderZonePackets = gameWorldPacket.BorderZonePackets;
			if (borderZonePackets.Count > 0)
			{
				this.method_5(borderZonePackets);
			}
		}

		// Token: 0x06009185 RID: 37253 RVA: 0x004B13FC File Offset: 0x004AF5FC
		public void method_5(List<GStruct174> packets)
		{
			using (List<GStruct174>.Enumerator enumerator = packets.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ClientWorld.Class1473 @class = new ClientWorld.Class1473();
					@class.packet = enumerator.Current;
					IPlayer player = this.clientGameWorld_0.RegisteredPlayers.FirstOrDefault(new Func<IPlayer, bool>(@class.method_0));
					if (player != null)
					{
						IPlayerOwner alivePlayerBridgeByProfileID = this.clientGameWorld_0.GetAlivePlayerBridgeByProfileID(player.ProfileId);
						this.clientGameWorld_0.BorderZones[@class.packet.Id].ProcessIncomingPacket(alivePlayerBridgeByProfileID, @class.packet.WillHit);
					}
				}
			}
		}

		// Token: 0x06009186 RID: 37254 RVA: 0x004B14AC File Offset: 0x004AF6AC
		public void method_6(IDataReader reader)
		{
			this.method_17();
			uint num = reader.ReadUInt32UsingBitRange(this.int_0);
			int num2 = 0;
			while ((long)num2 < (long)((ulong)num))
			{
				int num3 = reader.ReadLimitedInt32(0, 2700);
				EDoorState edoorState = (EDoorState)reader.ReadBits(5);
				string id = string.Empty;
				WorldInteractiveObject.WorldInteractiveDataPacketStruct worldInteractiveDataPacketStruct;
				if (this.dictionary_2.TryGetValue(num3, out worldInteractiveDataPacketStruct))
				{
					id = worldInteractiveDataPacketStruct.Id;
				}
				else
				{
					Debug.LogErrorFormat("Interactive object {0} is not presented on the client side", new object[]
					{
						num3
					});
				}
				float angle = float.NaN;
				if ((edoorState & EDoorState.Interacting) != EDoorState.None)
				{
					angle = reader.ReadBits(5) * 15U - 180f;
				}
				this.dictionary_2[num3] = new WorldInteractiveObject.WorldInteractiveDataPacketStruct(id, edoorState, angle)
				{
					NetId = num3,
					Updated = true
				};
				num2++;
			}
			this.method_7(this.dictionary_2, false);
		}

		// Token: 0x06009187 RID: 37255 RVA: 0x004B1588 File Offset: 0x004AF788
		public void method_7(Dictionary<int, WorldInteractiveObject.WorldInteractiveDataPacketStruct> infos, bool init)
		{
			foreach (WorldInteractiveObject worldInteractiveObject in this.worldInteractiveObject_0)
			{
				WorldInteractiveObject.WorldInteractiveDataPacketStruct worldInteractiveDataPacketStruct;
				if (infos.TryGetValue(worldInteractiveObject.NetId, out worldInteractiveDataPacketStruct) && worldInteractiveDataPacketStruct.Updated)
				{
					if (init)
					{
						worldInteractiveObject.SetInitialSyncState(worldInteractiveDataPacketStruct);
					}
					else
					{
						worldInteractiveObject.SyncInteractState(worldInteractiveDataPacketStruct);
					}
				}
			}
		}

		// Token: 0x06009188 RID: 37256 RVA: 0x004B15DC File Offset: 0x004AF7DC
		public void method_8(List<LootSyncStruct> packets)
		{
			foreach (LootSyncStruct packet in packets)
			{
				this.method_9(packet);
			}
		}

		// Token: 0x06009189 RID: 37257 RVA: 0x004B162C File Offset: 0x004AF82C
		public void method_9(LootSyncStruct packet)
		{
			for (int i = 0; i < this.list_0.Count; i++)
			{
				if (this.list_0[i].Id == packet.Id)
				{
					this.list_0[i] = packet;
					return;
				}
			}
			this.list_0.Add(packet);
		}

		// Token: 0x0600918A RID: 37258 RVA: 0x004B1684 File Offset: 0x004AF884
		public void method_10(List<AirplaneDataPacketStruct> packets)
		{
			foreach (AirplaneDataPacketStruct packet in packets)
			{
				this.method_11(packet);
			}
		}

		// Token: 0x0600918B RID: 37259 RVA: 0x004B16D4 File Offset: 0x004AF8D4
		public void method_11(AirplaneDataPacketStruct packet)
		{
			for (int i = 0; i < this.list_1.Count; i++)
			{
				if (this.list_1[i].ObjectId == packet.ObjectId)
				{
					this.list_1[i] = packet;
					return;
				}
			}
			this.list_1.Add(packet);
		}

		// Token: 0x0600918C RID: 37260 RVA: 0x004B172C File Offset: 0x004AF92C
		public void method_12(GClass818<int, LootItem> lootItems)
		{
			for (int i = this.list_0.Count - 1; i >= 0; i--)
			{
				LootSyncStruct lootSyncStruct = this.list_0[i];
				LootItem lootItem;
				if (lootItems.TryGetByKey(lootSyncStruct.Id, out lootItem))
				{
					ObservedLootItem observedLootItem = lootItem as ObservedLootItem;
					if (observedLootItem != null)
					{
						observedLootItem.ApplyNetPacket(lootSyncStruct);
					}
					this.list_0.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600918D RID: 37261 RVA: 0x004B178C File Offset: 0x004AF98C
		public void method_13(List<RagdollPacketStruct> packets, Dictionary<int, ObservedCorpse> observedCorpses)
		{
			foreach (RagdollPacketStruct ragdollPacketStruct in packets)
			{
				ObservedCorpse observedCorpse;
				if (observedCorpses.TryGetValue(ragdollPacketStruct.Id, out observedCorpse) && observedCorpse.HasRagdoll)
				{
					try
					{
						observedCorpse.ApplyNetPacket(ragdollPacketStruct);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
			}
		}

		// Token: 0x0600918E RID: 37262 RVA: 0x004B180C File Offset: 0x004AFA0C
		public void method_14(List<GrenadeDataPacketStruct> packets, GClass818<int, Throwable> grenades)
		{
			foreach (GrenadeDataPacketStruct grenadeDataPacketStruct in packets)
			{
				Throwable throwable;
				if (grenades.TryGetByKey(grenadeDataPacketStruct.Id, out throwable))
				{
					throwable.ApplyNetPacket(grenadeDataPacketStruct);
				}
			}
		}

		// Token: 0x0600918F RID: 37263 RVA: 0x001D98F4 File Offset: 0x001D7AF4
		public void method_15(List<ArtilleryPacketStruct> packets, ClientShellingControllerClass clientShellingController)
		{
			clientShellingController.SyncProjectilesStates(ref packets);
		}

		// Token: 0x06009190 RID: 37264 RVA: 0x004B186C File Offset: 0x004AFA6C
		public void method_16(List<GStruct173> packets, MovingPlatform.GClass3596[] adapters)
		{
			for (int i = 0; i < packets.Count; i++)
			{
				adapters[(int)packets[i].Id].StoreNetPacket(packets[i]);
			}
		}

		// Token: 0x06009191 RID: 37265 RVA: 0x001D98FE File Offset: 0x001D7AFE
		public void Update()
		{
			this.method_12(this.clientGameWorld_0.LootItems);
			this.clientGameWorld_0.ClientSynchronizableObjectLogicProcessor.ProcessSyncObjectPackets(this.list_1);
		}

		// Token: 0x06009192 RID: 37266 RVA: 0x004B18A4 File Offset: 0x004AFAA4
		public void method_17()
		{
			if (this.dictionary_2 == null)
			{
				this.dictionary_2 = new Dictionary<int, WorldInteractiveObject.WorldInteractiveDataPacketStruct>(200);
			}
			foreach (WorldInteractiveObject worldInteractiveObject in this.worldInteractiveObject_0)
			{
				this.dictionary_2[worldInteractiveObject.NetId] = new WorldInteractiveObject.WorldInteractiveDataPacketStruct(worldInteractiveObject.Id, worldInteractiveObject.DoorState, worldInteractiveObject.CurrentAngle);
			}
		}

		// Token: 0x06009193 RID: 37267 RVA: 0x004B190C File Offset: 0x004AFB0C
		public Task Deserialize(EFTReaderClass reader)
		{
			reader = new EFTReaderClass(SimpleZlib.DecompressToBytes(reader.ReadBytesAndSize()));
			int position = reader.Position;
			ExfiltrationControllerClass.Instance.ReadStates(reader);
			BufferZoneControllerClass.Instance.ReadStates(reader);
			this.method_18(reader);
			this.method_19(reader);
			this.method_20(reader);
			this.method_21(reader);
			this.method_22(reader);
			EFTReaderClass reader2 = reader;
			BTRControllerClass btrController = this.clientGameWorld_0.BtrController;
			ClientWorld.smethod_1(reader2, (btrController != null) ? btrController.TransferItemsController : null, "BTR").HandleExceptions();
			EFTReaderClass reader3 = reader;
			TransitControllerAbstractClass transitController = this.clientGameWorld_0.TransitController;
			ClientWorld.smethod_1(reader3, (transitController != null) ? transitController.TransferItemsController : null, "BTR").HandleExceptions();
			this.method_25(reader);
			Debug.Log(string.Format("World::OnDeserialize, bytes read: {0}", reader.Position - position));
			return this.taskCompletionSource_0.Task;
		}

		// Token: 0x06009194 RID: 37268 RVA: 0x004B19F0 File Offset: 0x004AFBF0
		public void method_18(EFTReaderClass reader)
		{
			int num = reader.ReadInt();
			if (num <= 0)
			{
				return;
			}
			List<SmokeGrenadeDataPacketStruct> list = new List<SmokeGrenadeDataPacketStruct>(num);
			for (int i = 0; i < num; i++)
			{
				list.Add(SmokeGrenadeDataPacketStruct.Read(reader));
			}
			this.clientGameWorld_0.OnSmokeGrenadesDeserialized(list);
		}

		// Token: 0x06009195 RID: 37269 RVA: 0x004B1A34 File Offset: 0x004AFC34
		public void method_19(EFTReaderClass reader)
		{
			this.method_17();
			int num = reader.ReadInt();
			for (int i = 0; i < num; i++)
			{
				short num2 = reader.ReadShort();
				byte b = reader.ReadByte();
				EDoorState state = (EDoorState)(b & 239);
				bool isBroken = (b & 16) > 0;
				string id = string.Empty;
				WorldInteractiveObject.WorldInteractiveDataPacketStruct worldInteractiveDataPacketStruct;
				if (this.dictionary_2.TryGetValue((int)num2, out worldInteractiveDataPacketStruct))
				{
					id = worldInteractiveDataPacketStruct.Id;
				}
				else
				{
					Debug.LogErrorFormat("Interactive object {0} is not presented on the client side", new object[]
					{
						num2
					});
				}
				this.dictionary_2[(int)num2] = new WorldInteractiveObject.WorldInteractiveDataPacketStruct(id, state, float.NaN)
				{
					NetId = (int)num2,
					Updated = true,
					IsBroken = isBroken
				};
			}
			this.method_7(this.dictionary_2, true);
		}

		// Token: 0x06009196 RID: 37270 RVA: 0x004B1AFC File Offset: 0x004AFCFC
		public void method_20(EFTReaderClass reader)
		{
			int num = reader.ReadInt();
			if (num <= 0)
			{
				return;
			}
			Dictionary<int, LampController> dictionary = LocationScene.GetAllObjects<LampController>(true).Where(new Func<LampController, bool>(ClientWorld.Class1472.class1472_0.method_0)).ToDictionary(new Func<LampController, int>(ClientWorld.Class1472.class1472_0.method_1));
			for (int i = 0; i < num; i++)
			{
				int num2 = reader.ReadInt();
				Turnable.EState estate = (Turnable.EState)reader.ReadByte();
				LampController lampController;
				if (dictionary.TryGetValue(num2, out lampController))
				{
					if (lampController.LampState != estate)
					{
						lampController.Switch(estate);
					}
				}
				else
				{
					Debug.LogError(string.Format("Can't find lamp with netId:{0}", num2));
				}
			}
		}

		// Token: 0x06009197 RID: 37271 RVA: 0x004B1BB8 File Offset: 0x004AFDB8
		public void method_21(EFTReaderClass reader)
		{
			int num = reader.ReadInt();
			if (num <= 0)
			{
				return;
			}
			Dictionary<int, WindowBreaker> dictionary = new Dictionary<int, WindowBreaker>(num);
			foreach (WindowBreaker windowBreaker in LocationScene.GetAllObjects<WindowBreaker>(true).Where(new Func<WindowBreaker, bool>(ClientWorld.Class1472.class1472_0.method_2)))
			{
				if (dictionary.ContainsKey(windowBreaker.NetId))
				{
					Debug.LogErrorFormat("WindowBreaker with same id already exists, NetId: '{0}'", new object[]
					{
						windowBreaker.NetId
					});
				}
				else
				{
					dictionary.Add(windowBreaker.NetId, windowBreaker);
				}
			}
			int i = 0;
			while (i < num)
			{
				int num2 = reader.ReadInt();
				Vector3 hitPoint = reader.ReadVector3();
				WindowBreaker windowBreaker2;
				if (dictionary.TryGetValue(num2, out windowBreaker2))
				{
					try
					{
						WindowBreaker windowBreaker3 = windowBreaker2;
						DamageInfoStruct damageInfoStruct = default(DamageInfoStruct);
						damageInfoStruct.HitPoint = hitPoint;
						windowBreaker3.MakeHit(damageInfoStruct, true);
						goto IL_13A;
					}
					catch (Exception exception)
					{
						if (windowBreaker2 != null && windowBreaker2.transform != null)
						{
							Debug.LogErrorFormat("Can't break window: {0}", new object[]
							{
								windowBreaker2.transform.GetFullPath(true)
							});
						}
						Debug.LogException(exception);
						goto IL_13A;
					}
					goto IL_124;
				}
				goto IL_124;
				IL_13A:
				i++;
				continue;
				IL_124:
				Debug.LogError(string.Format("Can't find window with netId:{0}", num2));
				goto IL_13A;
			}
		}

		// Token: 0x06009198 RID: 37272 RVA: 0x004B1D28 File Offset: 0x004AFF28
		public void method_22(EFTReaderClass reader)
		{
			ushort num = reader.ReadUShort();
			if (num <= 0)
			{
				return;
			}
			SyncObjectProcessorClass synchronizableObjectLogicProcessor = this.clientGameWorld_0.SynchronizableObjectLogicProcessor;
			for (int i = 0; i < (int)num; i++)
			{
				byte type = reader.ReadByte();
				synchronizableObjectLogicProcessor.TakeFromPool((SynchronizableObjectType)type).Deserialize(reader);
			}
		}

		// Token: 0x06009199 RID: 37273 RVA: 0x004B1D70 File Offset: 0x004AFF70
		public static Task smethod_1(EFTReaderClass reader, TransferItemsControllerAbstractClass transferItemsController, string name)
		{
			ClientWorld.Struct355 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.reader = reader;
			@struct.transferItemsController = transferItemsController;
			@struct.name = name;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ClientWorld.Struct355>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600919A RID: 37274 RVA: 0x004B1DC4 File Offset: 0x004AFFC4
		public Task method_23(EFTReaderClass reader)
		{
			ClientWorld.Struct356 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.clientWorld_0 = this;
			@struct.reader = reader;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ClientWorld.Struct356>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600919B RID: 37275 RVA: 0x004B1E10 File Offset: 0x004B0010
		public Task<GClass1404> method_24(EFTReaderClass reader)
		{
			ClientWorld.Class1475 @class = new ClientWorld.Class1475();
			@class.clientWorld_0 = this;
			@class.reader = reader;
			bool flag = @class.reader.ReadBool();
			byte[] array = @class.reader.ReadBytesAndSize();
			Array.Resize<byte>(ref this.byte_0, this.byte_0.Length + array.Length);
			Array.Copy(array, 0, this.byte_0, this.byte_0.Length - array.Length, array.Length);
			if (!flag)
			{
				return Task.FromResult<GClass1404>(null);
			}
			return AsyncWorker.RunOnBackgroundThread<GClass1404>(new Func<GClass1404>(@class.method_0));
		}

		// Token: 0x0600919C RID: 37276 RVA: 0x004B1E98 File Offset: 0x004B0098
		public void method_25(EFTReaderClass reader)
		{
			GClass1364 readerStream = new GClass1364(reader.ReadBytesAndSize());
			this.clientGameWorld_0.SyncModule.Deserialize(readerStream);
		}

		// Token: 0x040079BB RID: 31163
		private Dictionary<int, WorldInteractiveObject.WorldInteractiveDataPacketStruct> dictionary_2;

		// Token: 0x040079BC RID: 31164
		[CompilerGenerated]
		private Action<int, Turnable.EState> action_0;

		// Token: 0x040079BD RID: 31165
		[CompilerGenerated]
		private Action<int, Vector3> action_1;

		// Token: 0x040079BE RID: 31166
		private readonly List<LootSyncStruct> list_0 = new List<LootSyncStruct>(8);

		// Token: 0x040079BF RID: 31167
		private readonly List<AirplaneDataPacketStruct> list_1 = new List<AirplaneDataPacketStruct>(16);

		// Token: 0x040079C0 RID: 31168
		private readonly TaskCompletionSource<object> taskCompletionSource_0 = new TaskCompletionSource<object>();

		// Token: 0x040079C1 RID: 31169
		private readonly GClass2072 gclass2072_0 = new GClass2072();

		// Token: 0x040079C2 RID: 31170
		private readonly IDataReader iDataReader = new GClass1364(new byte[16384]);

		// Token: 0x040079C3 RID: 31171
		private ClientGameWorld clientGameWorld_0;

		// Token: 0x040079C4 RID: 31172
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x040079C5 RID: 31173
		private TimeSpan timeSpan_0;

		// Token: 0x040079C6 RID: 31174
		private byte[] byte_0 = Array.Empty<byte>();

		// Token: 0x02002A99 RID: 10905
		[CompilerGenerated]
		[Serializable]
		public class Class1472
		{
			// Token: 0x06012A84 RID: 76420 RVA: 0x0024301E File Offset: 0x0024121E
			public bool method_0(LampController x)
			{
				return x.NetId != 0;
			}

			// Token: 0x06012A85 RID: 76421 RVA: 0x00243029 File Offset: 0x00241229
			public int method_1(LampController x)
			{
				return x.NetId;
			}

			// Token: 0x06012A86 RID: 76422 RVA: 0x00243031 File Offset: 0x00241231
			public bool method_2(WindowBreaker x)
			{
				return x.AvailableToSync;
			}

			// Token: 0x0400F1D3 RID: 61907
			public static readonly ClientWorld.Class1472 class1472_0 = new ClientWorld.Class1472();

			// Token: 0x0400F1D4 RID: 61908
			public static Func<LampController, bool> func_0;

			// Token: 0x0400F1D5 RID: 61909
			public static Func<LampController, int> func_1;

			// Token: 0x0400F1D6 RID: 61910
			public static Func<WindowBreaker, bool> func_2;
		}

		// Token: 0x02002A9A RID: 10906
		[CompilerGenerated]
		public class Class1473
		{
			// Token: 0x06012A88 RID: 76424 RVA: 0x00243041 File Offset: 0x00241241
			public bool method_0(IPlayer x)
			{
				return x.Id == this.packet.PlayerId;
			}

			// Token: 0x0400F1D7 RID: 61911
			public GStruct174 packet;
		}

		// Token: 0x02002A9B RID: 10907
		[CompilerGenerated]
		public class Class1474
		{
			// Token: 0x06012A8A RID: 76426 RVA: 0x0024305E File Offset: 0x0024125E
			public void method_0()
			{
				this.itemDescriptor = this.reader.ReadEFTItemDescriptor();
			}

			// Token: 0x0400F1D8 RID: 61912
			public InventoryDescriptorClass itemDescriptor;

			// Token: 0x0400F1D9 RID: 61913
			public EFTReaderClass reader;
		}

		// Token: 0x02002A9C RID: 10908
		[CompilerGenerated]
		public class Class1475
		{
			// Token: 0x06012A8C RID: 76428 RVA: 0x0068FB44 File Offset: 0x0068DD44
			public GClass1404 method_0()
			{
				this.clientWorld_0.byte_0 = SimpleZlib.DecompressToBytes(this.clientWorld_0.byte_0);
				this.reader = new EFTReaderClass(this.clientWorld_0.byte_0);
				GClass1404 result = EFTItemSerializerClass.DeserializeLootData(this.reader.ReadEFTLootDataDescriptor());
				this.clientWorld_0.byte_0 = Array.Empty<byte>();
				return result;
			}

			// Token: 0x0400F1DA RID: 61914
			public ClientWorld clientWorld_0;

			// Token: 0x0400F1DB RID: 61915
			public EFTReaderClass reader;
		}
	}
}
