using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BattlEye;
using Comfort.Common;
using ComponentAce.Compression.Libs.zlib;
using CustomPlayerLoopSystem;
using Diz.Utils;
using EFT.Network;
using EFT.Network.Transport;
using EFT.UI;
using Newtonsoft.Json;
using SaberClient;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001295 RID: 4757
	public class NetworkGameSession : AbstractGameSession, Class1650.Interface12, GInterface228, GInterface166, IBattlEyeClientRequestHandler
	{
		// Token: 0x14000239 RID: 569
		// (add) Token: 0x060097DB RID: 38875 RVA: 0x004C3598 File Offset: 0x004C1798
		// (remove) Token: 0x060097DC RID: 38876 RVA: 0x004C35D0 File Offset: 0x004C17D0
		public event Action<string, float?> OnStatusChanged
		{
			[CompilerGenerated]
			add
			{
				Action<string, float?> action = this.action_0;
				Action<string, float?> action2;
				do
				{
					action2 = action;
					Action<string, float?> value2 = (Action<string, float?>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string, float?>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, float?> action = this.action_0;
				Action<string, float?> action2;
				do
				{
					action2 = action;
					Action<string, float?> value2 = (Action<string, float?>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string, float?>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x060097DD RID: 38877 RVA: 0x004C3608 File Offset: 0x004C1808
		public static NetworkGameSession smethod_0(Interface13 game, string profileId, string token, LoggerClass logger, Action onConnected = null)
		{
			UNetUpdate.OnUpdate += GClass3064.Default.Update;
			string name = "Play session(" + profileId + ")";
			NetworkGameSession networkGameSession = AbstractGameSession.Create<NetworkGameSession>(game.Transform, name, profileId, token);
			GClass3064.Default.AddMessageListener(82, new Action<GStruct416>(networkGameSession.method_3));
			GClass3064.Default.AddMessageListener(83, new Action<GStruct416>(networkGameSession.method_4));
			GClass3064.Default.AddMessageListener(84, new Action<GStruct416>(networkGameSession.method_9));
			GClass3064.Default.AddMessageListener(85, new Action<GStruct416>(networkGameSession.method_5));
			GClass3064.Default.AddMessageListener(92, new Action<GStruct416>(networkGameSession.method_8));
			networkGameSession.method_17();
			networkGameSession.compositeDisposableClass.AddDisposable(GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3546>(new Action<GClass3546>(networkGameSession.method_16)));
			networkGameSession.compositeDisposableClass.AddDisposable(GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3560>(new Action<GClass3560>(networkGameSession.method_15)));
			networkGameSession.class1650_0 = Class1650.smethod_0(networkGameSession);
			networkGameSession.interface13_0 = game;
			networkGameSession.action_1 = onConnected;
			networkGameSession.class400_0 = new NetworkGameSession.Class400(LoggerMode.Add);
			networkGameSession.ObserveOnly = false;
			networkGameSession.loggerClass = logger;
			return networkGameSession;
		}

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x060097DE RID: 38878 RVA: 0x001DCB78 File Offset: 0x001DAD78
		// (set) Token: 0x060097DF RID: 38879 RVA: 0x001DCB80 File Offset: 0x001DAD80
		public bool ObserveOnly { get; set; }

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x060097E0 RID: 38880 RVA: 0x001DCB89 File Offset: 0x001DAD89
		// (set) Token: 0x060097E1 RID: 38881 RVA: 0x001DCB91 File Offset: 0x001DAD91
		public byte[] OpenEncryptionKey { get; set; }

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x060097E2 RID: 38882 RVA: 0x001DCB9A File Offset: 0x001DAD9A
		// (set) Token: 0x060097E3 RID: 38883 RVA: 0x001DCBA2 File Offset: 0x001DADA2
		public int OpenEncryptionKeyLength { get; set; }

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x060097E4 RID: 38884 RVA: 0x001DCBAB File Offset: 0x001DADAB
		// (set) Token: 0x060097E5 RID: 38885 RVA: 0x004C3740 File Offset: 0x004C1940
		public static double Rtt
		{
			get
			{
				return NetworkGameSession.double_0;
			}
			set
			{
				NetworkGameSession.double_0 = value;
				double val = NetworkGameSession.double_0 / 1000.0;
				NetworkGameSession.gclass837_0.AddValue(val);
				double rangeDiff = NetworkGameSession.gclass837_0.RangeDiff;
				NetworkGameSession.gclass801_0.AddValue(rangeDiff);
			}
		}

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x060097E6 RID: 38886 RVA: 0x001DCBB2 File Offset: 0x001DADB2
		// (set) Token: 0x060097E7 RID: 38887 RVA: 0x001DCBC6 File Offset: 0x001DADC6
		public static bool ClientServerConnectionLags
		{
			get
			{
				return Time.time - NetworkGameSession.float_1 < NetworkGameSession.float_0;
			}
			set
			{
				NetworkGameSession.float_1 = Time.time;
			}
		}

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x060097E8 RID: 38888 RVA: 0x001DCBD2 File Offset: 0x001DADD2
		// (set) Token: 0x060097E9 RID: 38889 RVA: 0x001DCBD9 File Offset: 0x001DADD9
		public static int LossPercent { get; set; }

		// Token: 0x060097EA RID: 38890 RVA: 0x001DCBE1 File Offset: 0x001DADE1
		public void method_1(GClass3070 configuration, string address, int port)
		{
			this.class1650_0.method_1(configuration, address, port);
		}

		// Token: 0x060097EB RID: 38891 RVA: 0x001DCBF1 File Offset: 0x001DADF1
		public void OnConnect(GClass3071 connection)
		{
			base.Connection = connection;
			GClass2345.GClass3071_0 = connection;
			this.method_7(GClass3064.Default.Connection.Address);
			this.method_2();
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x060097EC RID: 38892 RVA: 0x004C3784 File Offset: 0x004C1984
		public void OnDisconnect(GClass3071 connection)
		{
			Debug.Log("ConnectionClient.ISession.OnDisconnect");
			GClass2345.GClass3071_0 = null;
			base.Connection = null;
			this.class1650_0.method_2();
			this.interface13_0.Stop();
			GStruct418 disconnectionReason = connection.GetDisconnectionReason();
			if (disconnectionReason.Reason == SystemReasonDisconnection.Timeout)
			{
				this.interface13_0.BackEndSession.SendDisconnectEvent(base.ProfileId, GClass1809.GetHostIP(), disconnectionReason.Address).HandleExceptions();
			}
			GClass3064.Default.RemoveMessageListener();
			GClass3064.Default.Shutdown();
			AsyncWorker.RunOnBackgroundThread(new Action(NetworkGameSession.Class1668.class1668_0.method_0));
		}

		// Token: 0x060097ED RID: 38893 RVA: 0x004C3830 File Offset: 0x004C1A30
		public void method_2()
		{
			AbstractGameSession.Class1098 message = new AbstractGameSession.Class1098
			{
				String_0 = base.ProfileId,
				String_1 = base.Token,
				Bool_0 = this.ObserveOnly,
				Byte_0 = this.OpenEncryptionKey,
				Int_0 = this.OpenEncryptionKeyLength,
				String_2 = this.interface13_0.LocationId
			};
			base.Connection.Send(NetworkChannel.Reliable, 82, message);
		}

		// Token: 0x060097EE RID: 38894 RVA: 0x004C38A0 File Offset: 0x004C1AA0
		public void method_3(GStruct416 message)
		{
			Debug.Log("OnAcceptResponse");
			GClass3071 connection = message.Connection;
			GClass3064.Default.RemoveMessageListener(82);
			AbstractGameSession.Class1102 response;
			try
			{
				response = message.ReadMessage<AbstractGameSession.Class1102>();
			}
			catch (Exception message2)
			{
				Debug.LogError(message2);
				this.interface13_0.Abort("Game aborted. Invalid network protocol version.");
				return;
			}
			try
			{
				this.method_6(response).HandleExceptions();
			}
			catch (Exception message3)
			{
				Debug.LogError(message3);
				this.interface13_0.Abort("Game aborted. Try reconnect.");
			}
		}

		// Token: 0x060097EF RID: 38895 RVA: 0x004C3930 File Offset: 0x004C1B30
		public void method_4(GStruct416 message)
		{
			Debug.Log("OnRejectResponse");
			GClass3071 connection = message.Connection;
			GClass3064.Default.RemoveMessageListener(82);
			string error;
			try
			{
				switch (message.ReadMessage<AbstractGameSession.Class1103>().Int_4)
				{
				case 100500:
					error = "Internal Error: client and server location mismatch";
					break;
				case 100501:
					error = "Game aborted. Invalid user profile";
					break;
				case 100502:
					error = "Game aborted. Invalid session";
					break;
				case 100503:
					error = "Internal Error: client messaging queue fail";
					break;
				default:
					error = "Game aborted. Internal error";
					break;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				error = "Game aborted. Invalid network protocol version.";
			}
			this.interface13_0.Abort(error);
		}

		// Token: 0x060097F0 RID: 38896 RVA: 0x004C39D8 File Offset: 0x004C1BD8
		public void method_5(GStruct416 message)
		{
			AbstractGameSession.Class1104 @class = message.ReadMessage<AbstractGameSession.Class1104>();
			Action<string, float?> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action("Synchronizing with other players", new float?(@class.Float_0));
		}

		// Token: 0x060097F1 RID: 38897 RVA: 0x004C3A10 File Offset: 0x004C1C10
		public Task method_6(AbstractGameSession.Class1102 response)
		{
			NetworkGameSession.Struct551 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.networkGameSession_0 = this;
			@struct.response = response;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NetworkGameSession.Struct551>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060097F2 RID: 38898 RVA: 0x004C3A5C File Offset: 0x004C1C5C
		public void method_7(string serverIp)
		{
			IPAddress ipaddress;
			IPAddress.TryParse(serverIp, out ipaddress);
			NetworkGameSession.Class399 @object = new NetworkGameSession.Class399(LoggerMode.None);
			uint serverAddress = 0U;
			if (ipaddress != null)
			{
				byte[] addressBytes = ipaddress.GetAddressBytes();
				serverAddress = (uint)((int)addressBytes[0] << 24 | (int)addressBytes[1] << 16 | (int)addressBytes[2] << 8 | (int)addressBytes[3]);
			}
			BEClient.Start("Escape from Tarkov 0.16.9.0.40087", serverAddress, (ushort)GClass3064.Default.Connection.Port, this, new BEClient.LogDelegate(@object.Log), new BEClient.IsLogLevelEnabledDelegate(@object.IsEnabled));
			this.OpenEncryptionKey = BEClient.OpenEncryptionKey;
			this.OpenEncryptionKeyLength = BEClient.OpenEncryptionKeyLength;
		}

		// Token: 0x060097F3 RID: 38899 RVA: 0x001DCC2B File Offset: 0x001DAE2B
		public void OnRequestRestart(BEClient.ERestartReason reason)
		{
		}

		// Token: 0x060097F4 RID: 38900 RVA: 0x001DCC2D File Offset: 0x001DAE2D
		public void OnSendPacket(byte[] bePacket)
		{
			base.Connection.Send(NetworkChannel.Reliable, 92, new AbstractGameSession.Class1105
			{
				Byte_0 = bePacket
			});
		}

		// Token: 0x060097F5 RID: 38901 RVA: 0x001DCC49 File Offset: 0x001DAE49
		public void method_8(GStruct416 netMsg)
		{
			BEClient.AcceptServerPacket(netMsg.ReadMessage<AbstractGameSession.Class1105>().Byte_0);
		}

		// Token: 0x060097F6 RID: 38902 RVA: 0x004C3AEC File Offset: 0x004C1CEC
		public void method_9(GStruct416 message)
		{
			AbstractGameSession.Class1106 @class = message.ReadMessage<AbstractGameSession.Class1106>();
			this.method_10(@class.Int_0, @class.Byte_0, @class.Byte_1).HandleExceptions();
		}

		// Token: 0x060097F7 RID: 38903 RVA: 0x004C3B20 File Offset: 0x004C1D20
		public Task method_10(int id, byte[] prefabsData, byte[] customizationsData)
		{
			NetworkGameSession.Struct550 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.networkGameSession_0 = this;
			@struct.id = id;
			@struct.prefabsData = prefabsData;
			@struct.customizationsData = customizationsData;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NetworkGameSession.Struct550>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060097F8 RID: 38904 RVA: 0x001DCC5C File Offset: 0x001DAE5C
		public void method_11(int id, float progressValue)
		{
			base.Connection.Send(NetworkChannel.Reliable, 86, new AbstractGameSession.Class1107
			{
				String_0 = base.ProfileId,
				Int_0 = id,
				Float_0 = progressValue
			});
		}

		// Token: 0x060097F9 RID: 38905 RVA: 0x001DCC8B File Offset: 0x001DAE8B
		public void method_12(GStruct416 networkMessage)
		{
			Debug.Log("OnStartAuthority()");
			this.interface13_0.Spawn();
		}

		// Token: 0x060097FA RID: 38906 RVA: 0x004C3B7C File Offset: 0x004C1D7C
		public void Spawn()
		{
			Debug.Log("NetworkGameSession.Spawn");
			base.AddMessageListener(NetworkMessageType.MsgWorldSpawn, new Action<GStruct416>(this.method_13));
			base.AddMessageListener(NetworkMessageType.MsgWorldSpawnLoot, new Action<GStruct416>(this.interface13_0.WorldSpawnLoot));
			base.AddMessageListener(NetworkMessageType.MsgObserverDespawn, new Action<GStruct416>(this.method_36));
			base.AddMessageListener(NetworkMessageType.MsgPlayerSpawn, new Action<GStruct416>(this.method_35));
			this.method_18();
		}

		// Token: 0x060097FB RID: 38907 RVA: 0x001DCCA2 File Offset: 0x001DAEA2
		public void method_13(GStruct416 message)
		{
			this.method_14(message).HandleExceptions();
		}

		// Token: 0x060097FC RID: 38908 RVA: 0x004C3BF0 File Offset: 0x004C1DF0
		public Task method_14(GStruct416 message)
		{
			NetworkGameSession.Struct549 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.networkGameSession_0 = this;
			@struct.message = message;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NetworkGameSession.Struct549>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060097FD RID: 38909 RVA: 0x001DCCB0 File Offset: 0x001DAEB0
		public void Respawn()
		{
			Debug.Log("NetworkGameSession.RespawnPlayer");
			this.method_19();
		}

		// Token: 0x060097FE RID: 38910 RVA: 0x001DCCC2 File Offset: 0x001DAEC2
		public void StartGame()
		{
			Debug.Log("NetworkGameSession.StartGame()");
			this.method_20();
		}

		// Token: 0x060097FF RID: 38911 RVA: 0x001DCCD4 File Offset: 0x001DAED4
		public void StartGameAfterTeleport()
		{
			Debug.Log("NetworkGameSession.StartGameAfterTeleport()");
			this.method_21();
		}

		// Token: 0x06009800 RID: 38912 RVA: 0x001DCCE6 File Offset: 0x001DAEE6
		public void RestartGameInitiate()
		{
			Debug.Log("NetworkGameSession.RestartGameInitiate()");
			this.method_22();
		}

		// Token: 0x06009801 RID: 38913 RVA: 0x001DCCF8 File Offset: 0x001DAEF8
		public void RestartGame()
		{
			Debug.Log("NetworkGameSession.RestartGame()");
			this.method_23();
		}

		// Token: 0x06009802 RID: 38914 RVA: 0x001DCD0A File Offset: 0x001DAF0A
		public void StopGame()
		{
			Debug.Log("NetworkGameSession.StopGame()");
			this.method_25();
		}

		// Token: 0x06009803 RID: 38915 RVA: 0x001DCD1C File Offset: 0x001DAF1C
		public void GameStarted()
		{
			Debug.Log("NetworkGameSession.GameStarted()");
			this.method_24();
		}

		// Token: 0x06009804 RID: 38916 RVA: 0x001DCD2E File Offset: 0x001DAF2E
		public void ReportVoipAbuse()
		{
			this.method_30();
		}

		// Token: 0x06009805 RID: 38917 RVA: 0x001DCD36 File Offset: 0x001DAF36
		public void PlayerEffectsPause(string playerProfileID, bool isPaused)
		{
			this.method_31(playerProfileID, isPaused);
		}

		// Token: 0x06009806 RID: 38918 RVA: 0x001DCD40 File Offset: 0x001DAF40
		public void method_15(GClass3560 invokedEvent)
		{
			this.method_29(invokedEvent.PlayerID);
		}

		// Token: 0x06009807 RID: 38919 RVA: 0x001DCD4E File Offset: 0x001DAF4E
		public void method_16(GClass3546 invokedEvent)
		{
			this.method_31(invokedEvent.PlayerProfileID, invokedEvent.IsPaused);
		}

		// Token: 0x06009808 RID: 38920 RVA: 0x001DCD62 File Offset: 0x001DAF62
		public void OnPlayerNpcStatisticsChanged(string playerProfileID, string statisticsType, int valueToSet)
		{
			this.method_32(playerProfileID, statisticsType, valueToSet);
		}

		// Token: 0x06009809 RID: 38921 RVA: 0x004C3C3C File Offset: 0x004C1E3C
		public void method_17()
		{
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcStartAuthority, new Action<GStruct416>(this.method_12));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcGameSpawned, new Action<GStruct416>(this.method_37));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcGameMatching, new Action<GStruct416>(this.method_38));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcGameStarting, new Action<GStruct416>(this.method_39));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcGameStartingWithTeleport, new Action<GStruct416>(this.method_40));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcGameStarted, new Action<GStruct416>(this.method_41));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcGameRestarting, new Action<GStruct416>(this.method_42));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcGameRestarted, new Action<GStruct416>(this.method_43));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcGameStopping, new Action<GStruct416>(this.method_44));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcGameStopped, new Action<GStruct416>(this.method_45));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcSyncGameTime, new Action<GStruct416>(this.method_46));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcSoftStopNotification, new Action<GStruct416>(this.method_47));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcStartDisconnectionProcedure, new Action<GStruct416>(this.method_48));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcVoipAbuseNotification, new Action<GStruct416>(this.method_50));
			base.AddMessageListener(NetworkMessageType.MsgTypeCreateCorpse, new Action<GStruct416>(this.method_49));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcAirdropContainerData, new Action<GStruct416>(this.method_51));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcMineDirectionExplosion, new Action<GStruct416>(this.method_53));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcSuccessAirdropFlareEvent, new Action<GStruct416>(this.method_52));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcBufferZoneData, new Action<GStruct416>(this.method_54));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcSendClientRadioTransmitterData, new Action<GStruct416>(this.method_55));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcSendObserverRadioTransmitterData, new Action<GStruct416>(this.method_56));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcSendTraderServicesData, new Action<GStruct416>(this.method_58));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcSyncLighthouseTraderZoneData, new Action<GStruct416>(this.method_59));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcSendCompletedAchievementsData, new Action<GStruct416>(this.method_60));
			base.AddMessageListener(NetworkMessageType.MsgTypeRpcSendLeftHandData, new Action<GStruct416>(this.method_57));
		}

		// Token: 0x0600980A RID: 38922 RVA: 0x001DCD6D File Offset: 0x001DAF6D
		public void method_18()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdSpawn, new GClass1680(MonoBehaviourSingleton<PreloaderUI>.Instance.Size));
		}

		// Token: 0x0600980B RID: 38923 RVA: 0x001DCD87 File Offset: 0x001DAF87
		public void method_19()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdRespawn);
		}

		// Token: 0x0600980C RID: 38924 RVA: 0x001DCD92 File Offset: 0x001DAF92
		public void method_20()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdStartGame);
		}

		// Token: 0x0600980D RID: 38925 RVA: 0x001DCD9D File Offset: 0x001DAF9D
		public void method_21()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdStartGameAfterTeleport);
		}

		// Token: 0x0600980E RID: 38926 RVA: 0x001DCDA8 File Offset: 0x001DAFA8
		public void method_22()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdRestartGameInitiate);
		}

		// Token: 0x0600980F RID: 38927 RVA: 0x001DCDB3 File Offset: 0x001DAFB3
		public void method_23()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdRestartGame);
		}

		// Token: 0x06009810 RID: 38928 RVA: 0x001DCDBE File Offset: 0x001DAFBE
		public void method_24()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdGameStarted);
		}

		// Token: 0x06009811 RID: 38929 RVA: 0x001DCDC9 File Offset: 0x001DAFC9
		public void method_25()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdStopGame);
		}

		// Token: 0x06009812 RID: 38930 RVA: 0x001DCDD4 File Offset: 0x001DAFD4
		public void method_26()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdSyncGameTime);
		}

		// Token: 0x06009813 RID: 38931 RVA: 0x001DCDDF File Offset: 0x001DAFDF
		public void method_27()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdDisconnectAcceptedOnClient);
		}

		// Token: 0x06009814 RID: 38932 RVA: 0x001DCDEA File Offset: 0x001DAFEA
		public void method_28()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdWorldSpawnConfirm);
		}

		// Token: 0x06009815 RID: 38933 RVA: 0x001DCDF5 File Offset: 0x001DAFF5
		public void method_29(int playerId)
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdSpawnConfirm, new GClass1681(playerId));
		}

		// Token: 0x06009816 RID: 38934 RVA: 0x001DCE06 File Offset: 0x001DB006
		public void method_30()
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdReportVoipAbuse);
		}

		// Token: 0x06009817 RID: 38935 RVA: 0x001DCE11 File Offset: 0x001DB011
		public void method_31(string playerProfileID, bool isPaused)
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdPlayerEffectsPause, new GClass1682(playerProfileID, isPaused));
		}

		// Token: 0x06009818 RID: 38936 RVA: 0x001DCE23 File Offset: 0x001DB023
		public void method_32(string playerProfileID, string statisticsType, int valueToSet)
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdOnPlayerKeeperStatisticsChanged, new GClass1683(playerProfileID, statisticsType, valueToSet));
		}

		// Token: 0x06009819 RID: 38937 RVA: 0x001DCE36 File Offset: 0x001DB036
		public void method_33(string playerProfileID)
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdGetRadiotransmitterData, new GClass1684(playerProfileID));
		}

		// Token: 0x0600981A RID: 38938 RVA: 0x001DCE47 File Offset: 0x001DB047
		public void method_34(string playerProfileID, string traderId)
		{
			base.Send(NetworkChannel.Reliable, NetworkMessageType.MsgTypeCmdGetTraderServicesData, new GClass1685(playerProfileID, traderId));
		}

		// Token: 0x0600981B RID: 38939 RVA: 0x001DCE59 File Offset: 0x001DB059
		public void CmdGetRadiotransmitterData(string playerProfileID)
		{
			this.method_33(playerProfileID);
		}

		// Token: 0x0600981C RID: 38940 RVA: 0x001DCE62 File Offset: 0x001DB062
		public void CmdGetTraderServicesData(string playerProfileID, string traderId)
		{
			this.method_34(playerProfileID, traderId);
		}

		// Token: 0x0600981D RID: 38941 RVA: 0x001DCE6C File Offset: 0x001DB06C
		public void method_35(GStruct416 message)
		{
			this.eFTReaderClass.SetBuffer(message.buffer);
			this.interface13_0.PlayerSpawn(this.eFTReaderClass, new Callback<int>(this.method_61));
		}

		// Token: 0x0600981E RID: 38942 RVA: 0x001DCE9D File Offset: 0x001DB09D
		public void method_36(GStruct416 message)
		{
			this.eFTReaderClass.SetBuffer(message.buffer);
			this.interface13_0.ObserverDespawn(this.eFTReaderClass, new Callback<int>(this.method_62));
		}

		// Token: 0x0600981F RID: 38943 RVA: 0x001DCECE File Offset: 0x001DB0CE
		public void method_37(GStruct416 networkMessage)
		{
			this.interface13_0.GameSpawned().HandleExceptions();
		}

		// Token: 0x06009820 RID: 38944 RVA: 0x004C3E40 File Offset: 0x004C2040
		public void method_38(GStruct416 networkMessage)
		{
			GClass1687 gclass = networkMessage.ReadMessage<GClass1687>();
			this.interface13_0.GameMatching(gclass.ActivitiesCounter, gclass.MinCounter, gclass.Seconds);
		}

		// Token: 0x06009821 RID: 38945 RVA: 0x004C3E74 File Offset: 0x004C2074
		public void method_39(GStruct416 networkMessage)
		{
			GClass1688 gclass = networkMessage.ReadMessage<GClass1688>();
			this.interface13_0.GameStarting(gclass.Seconds);
		}

		// Token: 0x06009822 RID: 38946 RVA: 0x004C3E9C File Offset: 0x004C209C
		public void method_40(GStruct416 networkMessage)
		{
			GClass1689 gclass = networkMessage.ReadMessage<GClass1689>();
			this.interface13_0.GameStartingWithTeleport(gclass.Position, gclass.ExfiltrationId, gclass.EntryPoint);
		}

		// Token: 0x06009823 RID: 38947 RVA: 0x004C3ED0 File Offset: 0x004C20D0
		public void method_41(GStruct416 networkMessage)
		{
			GClass1690 gclass = networkMessage.ReadMessage<GClass1690>();
			this.interface13_0.GameStarted(gclass.PastTime, gclass.SessionSeconds);
		}

		// Token: 0x06009824 RID: 38948 RVA: 0x001DCEE0 File Offset: 0x001DB0E0
		public void method_42(GStruct416 networkMessage)
		{
			this.interface13_0.GameRestarting();
		}

		// Token: 0x06009825 RID: 38949 RVA: 0x001DCEED File Offset: 0x001DB0ED
		public void method_43(GStruct416 networkMessage)
		{
			this.interface13_0.GameRestarted();
		}

		// Token: 0x06009826 RID: 38950 RVA: 0x001DCEFA File Offset: 0x001DB0FA
		public void method_44(GStruct416 networkMessage)
		{
			this.interface13_0.GameStopping();
		}

		// Token: 0x06009827 RID: 38951 RVA: 0x004C3EFC File Offset: 0x004C20FC
		public void method_45(GStruct416 networkMessage)
		{
			GClass1691 gclass = networkMessage.ReadMessage<GClass1691>();
			this.interface13_0.GameStopped(gclass.ExitStatus, TimeSpan.FromSeconds((double)gclass.PlaySeconds), gclass.ErrorCode);
		}

		// Token: 0x06009828 RID: 38952 RVA: 0x004C3F34 File Offset: 0x004C2134
		public void method_46(GStruct416 networkMessage)
		{
			GClass1692 gclass = networkMessage.ReadMessage<GClass1692>();
			this.dateTime_0 = EFTDateTimeClass.UtcNow;
			this.interface13_0.GameDateTime.Reset(DateTime.FromBinary(gclass.Time));
		}

		// Token: 0x06009829 RID: 38953 RVA: 0x004C3F70 File Offset: 0x004C2170
		public void method_47(GStruct416 networkMessage)
		{
			GClass1694 gclass = networkMessage.ReadMessage<GClass1694>();
			this.interface13_0.SoftStopNotification(TimeSpan.FromSeconds((double)gclass.SessionSeconds));
		}

		// Token: 0x0600982A RID: 38954 RVA: 0x004C3F9C File Offset: 0x004C219C
		public void method_48(GStruct416 networkMessage)
		{
			GClass1695 gclass = networkMessage.ReadMessage<GClass1695>();
			EDisconnectionCode disconnectionCode = (EDisconnectionCode)gclass.DisconnectionCode;
			GStruct161 gstruct = new GStruct161
			{
				DisconnectionCode = disconnectionCode,
				AdditionalInfo = gclass.AdditionalInfo,
				OriginalTechnicalMessage = gclass.TechnicalMessage
			};
			Debug.Log(gstruct);
			this.interface13_0.OnDisconnectStatusAccepted(gstruct);
			this.method_27();
		}

		// Token: 0x0600982B RID: 38955 RVA: 0x004C4004 File Offset: 0x004C2204
		public void method_49(GStruct416 networkMessage)
		{
			GClass1693 gclass = networkMessage.ReadMessage<GClass1693>();
			this.interface13_0.ParseCreateCorpseData(gclass.Data);
		}

		// Token: 0x0600982C RID: 38956 RVA: 0x004C402C File Offset: 0x004C222C
		public void method_50(GStruct416 networkMessage)
		{
			GClass1696 gclass = networkMessage.ReadMessage<GClass1696>();
			this.interface13_0.VoipAbuseNotification(gclass.Reporter);
		}

		// Token: 0x0600982D RID: 38957 RVA: 0x004C4054 File Offset: 0x004C2254
		public void method_51(GStruct416 networkMessage)
		{
			GClass1693 gclass = networkMessage.ReadMessage<GClass1693>();
			this.interface13_0.ParseAirdropContainerData(gclass.Data);
		}

		// Token: 0x0600982E RID: 38958 RVA: 0x004C407C File Offset: 0x004C227C
		public void method_52(GStruct416 networkMessage)
		{
			GClass1697 gclass = networkMessage.ReadMessage<GClass1697>();
			this.interface13_0.AirdropFlareSuccessEvent(gclass.CanSendAirdrop);
		}

		// Token: 0x0600982F RID: 38959 RVA: 0x004C40A4 File Offset: 0x004C22A4
		public void method_53(GStruct416 networkMessage)
		{
			GClass1693 gclass = networkMessage.ReadMessage<GClass1693>();
			this.interface13_0.ParseMineExplosionData(gclass.Data);
		}

		// Token: 0x06009830 RID: 38960 RVA: 0x004C40CC File Offset: 0x004C22CC
		public void method_54(GStruct416 networkMessage)
		{
			GClass1693 gclass = networkMessage.ReadMessage<GClass1693>();
			this.interface13_0.ParseBufferZoneData(gclass.Data);
		}

		// Token: 0x06009831 RID: 38961 RVA: 0x004C40F4 File Offset: 0x004C22F4
		public void method_55(GStruct416 networkMessage)
		{
			GClass1699 gclass = networkMessage.ReadMessage<GClass1699>();
			this.interface13_0.ReceiveClientRadioTransmitterData(gclass.Data);
		}

		// Token: 0x06009832 RID: 38962 RVA: 0x004C411C File Offset: 0x004C231C
		public void method_56(GStruct416 networkMessage)
		{
			GClass1699 gclass = networkMessage.ReadMessage<GClass1699>();
			this.interface13_0.ReceiveObserverRadioTransmitterData(gclass.Data);
		}

		// Token: 0x06009833 RID: 38963 RVA: 0x004C4144 File Offset: 0x004C2344
		public void method_57(GStruct416 networkMessage)
		{
			GClass1698 gclass = networkMessage.ReadMessage<GClass1698>();
			this.interface13_0.ReceiveLeftHandData(gclass.Data);
		}

		// Token: 0x06009834 RID: 38964 RVA: 0x004C416C File Offset: 0x004C236C
		public void method_58(GStruct416 networkMessage)
		{
			GClass1693 gclass = networkMessage.ReadMessage<GClass1693>();
			this.interface13_0.ReceiveTraderServicesData(gclass.Data);
		}

		// Token: 0x06009835 RID: 38965 RVA: 0x004C4194 File Offset: 0x004C2394
		public void method_59(GStruct416 networkMessage)
		{
			GClass1700 gclass = networkMessage.ReadMessage<GClass1700>();
			this.interface13_0.ReceiveLighthouseTraderZoneData(gclass.Data);
		}

		// Token: 0x06009836 RID: 38966 RVA: 0x004C41BC File Offset: 0x004C23BC
		public void method_60(GStruct416 networkMessage)
		{
			GClass1701 gclass = networkMessage.ReadMessage<GClass1701>();
			this.interface13_0.ReceiveCompletedAchievementsData(gclass.Data);
		}

		// Token: 0x06009837 RID: 38967 RVA: 0x004C41E4 File Offset: 0x004C23E4
		public void FixedUpdate()
		{
			if (GClass3064.Default.Connection == null)
			{
				return;
			}
			GStruct420 statistics = GClass3064.Default.Connection.GetStatistics();
			NetworkGameSession.Rtt = (double)Mathf.RoundToInt(statistics.Rtt);
			NetworkGameSession.LossPercent = Mathf.RoundToInt(statistics.Lose * 100f);
		}

		// Token: 0x06009838 RID: 38968 RVA: 0x004C4234 File Offset: 0x004C2434
		public void Update()
		{
			BEClient.Update();
			if (this.interface13_0.GameDateTime == null)
			{
				return;
			}
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			if (utcNow - this.dateTime_0 > this.timeSpan_0 || utcNow <= this.dateTime_0)
			{
				this.dateTime_0 = utcNow;
				this.method_26();
			}
		}

		// Token: 0x06009839 RID: 38969 RVA: 0x001DCF07 File Offset: 0x001DB107
		public override void OnDestroy()
		{
			this.compositeDisposableClass.Dispose();
			BEClient.Stop();
			UNetUpdate.OnUpdate -= GClass3064.Default.Update;
		}

		// Token: 0x0600983C RID: 38972 RVA: 0x004C42E4 File Offset: 0x004C24E4
		[CompilerGenerated]
		public void method_61(Result<int> result)
		{
			if (result.Failed)
			{
				Debug.LogErrorFormat("Can't spawn player with playerId:{0} error:{1}", new object[]
				{
					result.Value,
					result.Error
				});
			}
			this.method_29(result.Value);
		}

		// Token: 0x0600983D RID: 38973 RVA: 0x001DCF52 File Offset: 0x001DB152
		[CompilerGenerated]
		public void method_62(Result<int> result)
		{
			if (!this.dictionary_1.Remove(result.Value) && result.Failed)
			{
				Debug.LogError(result.Error);
			}
		}

		// Token: 0x04007CA5 RID: 31909
		private LoggerClass loggerClass;

		// Token: 0x04007CA6 RID: 31910
		private static float float_0 = 0.7f;

		// Token: 0x04007CA7 RID: 31911
		private const string string_2 = "anticheat";

		// Token: 0x04007CA8 RID: 31912
		private const string string_3 = "resources";

		// Token: 0x04007CA9 RID: 31913
		[CompilerGenerated]
		private Action<string, float?> action_0;

		// Token: 0x04007CAA RID: 31914
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x04007CAB RID: 31915
		private Class1650 class1650_0;

		// Token: 0x04007CAC RID: 31916
		private Interface13 interface13_0;

		// Token: 0x04007CAD RID: 31917
		private DateTime dateTime_0;

		// Token: 0x04007CAE RID: 31918
		private readonly TimeSpan timeSpan_0 = TimeSpan.FromMinutes(6.0);

		// Token: 0x04007CAF RID: 31919
		private readonly Dictionary<int, EFTWriterClass> dictionary_1 = new Dictionary<int, EFTWriterClass>();

		// Token: 0x04007CB0 RID: 31920
		private NetworkGameSession.Class400 class400_0;

		// Token: 0x04007CB1 RID: 31921
		private Action action_1;

		// Token: 0x04007CB2 RID: 31922
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04007CB3 RID: 31923
		[CompilerGenerated]
		private byte[] byte_0;

		// Token: 0x04007CB4 RID: 31924
		[CompilerGenerated]
		private int int_0;

		// Token: 0x04007CB5 RID: 31925
		private readonly EFTReaderClass eFTReaderClass = new EFTReaderClass(Array.Empty<byte>());

		// Token: 0x04007CB6 RID: 31926
		private static readonly GClass837 gclass837_0 = new GClass837(20);

		// Token: 0x04007CB7 RID: 31927
		private static readonly GClass801 gclass801_0 = new GClass801(60);

		// Token: 0x04007CB8 RID: 31928
		private static double double_0;

		// Token: 0x04007CB9 RID: 31929
		private static float float_1;

		// Token: 0x04007CBA RID: 31930
		[CompilerGenerated]
		private static int int_1;

		// Token: 0x02002C0B RID: 11275
		public class Class399 : LoggerClass
		{
			// Token: 0x06012F5E RID: 77662 RVA: 0x0024610C File Offset: 0x0024430C
			public Class399(LoggerMode mode) : base("anticheat", mode, false)
			{
			}
		}

		// Token: 0x02002C0C RID: 11276
		public class Class400 : LoggerClass
		{
			// Token: 0x06012F5F RID: 77663 RVA: 0x0024611B File Offset: 0x0024431B
			public Class400(LoggerMode mode) : base("resources", mode, false)
			{
			}
		}

		// Token: 0x02002C0D RID: 11277
		[CompilerGenerated]
		[Serializable]
		public class Class1668
		{
			// Token: 0x06012F62 RID: 77666 RVA: 0x0024613E File Offset: 0x0024433E
			public void method_0()
			{
				SClientWrapper.Unload();
				BEClient.Stop();
			}

			// Token: 0x06012F63 RID: 77667 RVA: 0x0024614A File Offset: 0x0024434A
			public float method_1(LoadingProgressStruct p)
			{
				if (p.Stage != InitLevelStage.LoadingBundles)
				{
					return 0.8f + p.Progress * 0.2f;
				}
				return p.Progress * 0.8f;
			}

			// Token: 0x0400F87B RID: 63611
			public static readonly NetworkGameSession.Class1668 class1668_0 = new NetworkGameSession.Class1668();

			// Token: 0x0400F87C RID: 63612
			public static Action action_0;

			// Token: 0x0400F87D RID: 63613
			public static Func<LoadingProgressStruct, float> func_0;
		}

		// Token: 0x02002C0E RID: 11278
		[CompilerGenerated]
		public class Class1669
		{
			// Token: 0x06012F65 RID: 77669 RVA: 0x006AAC2C File Offset: 0x006A8E2C
			public ResourceKey[] method_0()
			{
				NetworkGameSession.Class1670 @class = new NetworkGameSession.Class1670();
				string text = SimpleZlib.Decompress(this.prefabsData, null);
				string text2 = SimpleZlib.Decompress(this.customizationsData, null);
				ResourceKey[] array = text.ParseJsonTo(Array.Empty<JsonConverter>());
				@class.solver = Singleton<CustomizationSolverClass>.Instance;
				MongoID[] array2 = text2.ParseJsonTo(Array.Empty<JsonConverter>());
				IEnumerable<ResourceKey> second = array2.Select(new Func<MongoID, ResourceKey>(@class.method_0));
				this.networkGameSession_0.class400_0.LogTrace("Load new profile data, id: '{0}'", new object[]
				{
					this.id
				});
				this.networkGameSession_0.class400_0.LogTrace("Resources ({0}):\n{1}", new object[]
				{
					array.Length,
					text
				});
				this.networkGameSession_0.class400_0.LogTrace("Customization ids ({0}):\n{1}", new object[]
				{
					array2.Length,
					text2
				});
				return array.Concat(second).ToArray<ResourceKey>();
			}

			// Token: 0x06012F66 RID: 77670 RVA: 0x0024617B File Offset: 0x0024437B
			public void method_1(float p)
			{
				if (Time.fixedTime - this.time < 1f)
				{
					return;
				}
				this.time = Time.time;
				this.networkGameSession_0.method_11(this.id, p);
			}

			// Token: 0x0400F87E RID: 63614
			public byte[] prefabsData;

			// Token: 0x0400F87F RID: 63615
			public byte[] customizationsData;

			// Token: 0x0400F880 RID: 63616
			public NetworkGameSession networkGameSession_0;

			// Token: 0x0400F881 RID: 63617
			public int id;

			// Token: 0x0400F882 RID: 63618
			public float time;
		}

		// Token: 0x02002C0F RID: 11279
		[CompilerGenerated]
		public class Class1670
		{
			// Token: 0x06012F68 RID: 77672 RVA: 0x002461B6 File Offset: 0x002443B6
			public ResourceKey method_0(MongoID x)
			{
				return this.solver.GetBundle(x);
			}

			// Token: 0x0400F883 RID: 63619
			public CustomizationSolverClass solver;
		}
	}
}
