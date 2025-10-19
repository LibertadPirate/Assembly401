using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x0200128F RID: 4751
public interface Interface13
{
	// Token: 0x06009736 RID: 38710
	Task Run(GInterface228 session, bool canRestart, GameDateTime gameDateTime, IDictionary<string, int> interactables, ResourceKey[] prefabs, string[] customizations, WeatherClass[] weathers, ESeason season, SeasonsSettingsClass seasonsSettings, float fixedDeltaTime, bool speedLimitsEnabled, GClass2175.Config speedLimits, VoipSettingsClass voipSettings = null);

	// Token: 0x170016BE RID: 5822
	// (get) Token: 0x06009737 RID: 38711
	GameDateTime GameDateTime { get; }

	// Token: 0x170016BF RID: 5823
	// (get) Token: 0x06009738 RID: 38712
	string LocationId { get; }

	// Token: 0x170016C0 RID: 5824
	// (get) Token: 0x06009739 RID: 38713
	Transform Transform { get; }

	// Token: 0x170016C1 RID: 5825
	// (get) Token: 0x0600973A RID: 38714
	IBackEndSession BackEndSession { get; }

	// Token: 0x0600973B RID: 38715
	void Stop();

	// Token: 0x0600973C RID: 38716
	void Abort(string error);

	// Token: 0x0600973D RID: 38717
	Task WorldSpawn(GStruct416 message);

	// Token: 0x0600973E RID: 38718
	void WorldSpawnLoot(GStruct416 message);

	// Token: 0x0600973F RID: 38719
	void PlayerSpawn(EFTReaderClass reader, Callback<int> callback);

	// Token: 0x06009740 RID: 38720
	void ObserverDespawn(EFTReaderClass reader, Callback<int> callback);

	// Token: 0x06009741 RID: 38721
	void Spawn();

	// Token: 0x06009742 RID: 38722
	Task GameSpawned();

	// Token: 0x06009743 RID: 38723
	void GameMatching(ushort activitiesCounter, ushort minCounter, int seconds);

	// Token: 0x06009744 RID: 38724
	void GameStarting(int seconds);

	// Token: 0x06009745 RID: 38725
	void GameStartingWithTeleport(Vector3 position, int exfiltrationId, string entryPoint);

	// Token: 0x06009746 RID: 38726
	void GameStarted(float pastTime, int sessionSeconds);

	// Token: 0x06009747 RID: 38727
	void GameRestarting();

	// Token: 0x06009748 RID: 38728
	void GameRestarted();

	// Token: 0x06009749 RID: 38729
	void GameStopping();

	// Token: 0x0600974A RID: 38730
	void GameStopped(ExitStatus exitStatus, TimeSpan playTime, int errorCode);

	// Token: 0x0600974B RID: 38731
	void SoftStopNotification(TimeSpan sessionTime);

	// Token: 0x0600974C RID: 38732
	void GetRadioTransmitterData(string profileID);

	// Token: 0x0600974D RID: 38733
	void GetTraderServicesData(string profileID, string traderId);

	// Token: 0x0600974E RID: 38734
	void OnDisconnectStatusAccepted(GStruct161 disconnectionReason);

	// Token: 0x0600974F RID: 38735
	void VoipAbuseNotification(string reporterId);

	// Token: 0x06009750 RID: 38736
	void ParseMineExplosionData(byte[] data);

	// Token: 0x06009751 RID: 38737
	void ParseAirdropContainerData(byte[] data);

	// Token: 0x06009752 RID: 38738
	void AirdropFlareSuccessEvent(bool canSendAirdrop);

	// Token: 0x06009753 RID: 38739
	void ParseBufferZoneData(byte[] data);

	// Token: 0x06009754 RID: 38740
	void ReceiveClientRadioTransmitterData(GStruct180 data);

	// Token: 0x06009755 RID: 38741
	void ReceiveObserverRadioTransmitterData(GStruct180 data);

	// Token: 0x06009756 RID: 38742
	void ReceiveTraderServicesData(byte[] packet);

	// Token: 0x06009757 RID: 38743
	void ReceiveLighthouseTraderZoneData(GStruct179 data);

	// Token: 0x06009758 RID: 38744
	void ReceiveCompletedAchievementsData(GStruct271 data);

	// Token: 0x06009759 RID: 38745
	void ReceiveLeftHandData(GClass1698.GStruct160 data);

	// Token: 0x0600975A RID: 38746
	void ParseCreateCorpseData(byte[] data);

	// Token: 0x0600975B RID: 38747
	void SendCommonEventData(ArraySegment<byte> segment);
}
