using System;
using EFT;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x020005A3 RID: 1443
public class SpawnMarker : MonoBehaviour
{
	// Token: 0x06002F60 RID: 12128 RVA: 0x0032FD90 File Offset: 0x0032DF90
	public static SpawnMarker Create(SpawnPointMarker spawnPointMarker, ESpawnCategory category, EPlayerSide side, string groupId, string infiltration, string botZoneName)
	{
		SpawnMarker spawnMarker = new GameObject(string.Format("{0} Marker", side)).AddComponent<SpawnMarker>();
		spawnMarker.SpawnPointMarker = spawnPointMarker;
		spawnMarker.transform.position = spawnPointMarker.SpawnPoint.Position;
		spawnMarker.transform.rotation = spawnPointMarker.SpawnPoint.Rotation;
		spawnMarker.Category = category;
		spawnMarker.Side = side;
		spawnMarker.GroupId = groupId;
		spawnMarker.Infiltration = infiltration;
		spawnMarker.BotZoneName = botZoneName;
		return spawnMarker;
	}

	// Token: 0x06002F61 RID: 12129 RVA: 0x0032FE10 File Offset: 0x0032E010
	public static SpawnMarker Create(ISpawnPoint spawnPoint, ESpawnCategory category, EPlayerSide side, string groupId, string infiltration, string botZoneName)
	{
		SpawnMarker spawnMarker = new GameObject(string.Format("{0} Marker", side)).AddComponent<SpawnMarker>();
		spawnMarker.transform.position = spawnPoint.Position;
		spawnMarker.transform.rotation = spawnPoint.Rotation;
		spawnMarker.Category = category;
		spawnMarker.Side = side;
		spawnMarker.GroupId = groupId;
		spawnMarker.Infiltration = infiltration;
		spawnMarker.BotZoneName = botZoneName;
		return spawnMarker;
	}

	// Token: 0x06002F62 RID: 12130 RVA: 0x0032FE80 File Offset: 0x0032E080
	public void OnDrawGizmos()
	{
		Color color;
		switch (this.Side)
		{
		case EPlayerSide.Usec:
			color = Color.red;
			goto IL_3D;
		case EPlayerSide.Bear:
			color = Color.green;
			goto IL_3D;
		case EPlayerSide.Savage:
			color = Color.blue;
			goto IL_3D;
		}
		throw new ArgumentOutOfRangeException();
		IL_3D:
		Gizmos.color = color;
		Vector3 direction = base.transform.TransformDirection(Vector3.up) * 20f;
		Gizmos.DrawRay(base.transform.position, direction);
		color.a = 0.5f;
		Gizmos.color = color;
		GClass850.DrawWireCube(base.transform.position, base.transform.rotation, new Vector3(1f, 0.01f, 1f));
		Gizmos.color = Color.white;
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.DrawLine(Vector3.zero, Vector3.forward * 2f * 0.3f);
		Gizmos.DrawLine(Vector3.forward * 2f * 0.3f, Vector3.forward * 1.5f * 0.3f + Vector3.left * 0.5f * 0.3f);
		Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * 0.3f, Vector3.forward * 1.5f * 0.3f + Vector3.right * 0.5f * 0.3f);
	}

	// Token: 0x0400253D RID: 9533
	public ESpawnCategory Category;

	// Token: 0x0400253E RID: 9534
	public EPlayerSide Side;

	// Token: 0x0400253F RID: 9535
	public string GroupId;

	// Token: 0x04002540 RID: 9536
	public string Infiltration;

	// Token: 0x04002541 RID: 9537
	public string BotZoneName;

	// Token: 0x04002542 RID: 9538
	public SpawnPointMarker SpawnPointMarker;
}
