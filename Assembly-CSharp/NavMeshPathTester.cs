using System;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000709 RID: 1801
public class NavMeshPathTester : MonoBehaviour
{
	// Token: 0x06003B67 RID: 15207 RVA: 0x0035E4FC File Offset: 0x0035C6FC
	public void BuildPath()
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.CalculatePath(this.pointA.position, this.pointB.position, -1, navMeshPath);
		BotZoneDebug botZoneDebug = UnityEngine.Object.FindObjectOfType<BotZoneDebug>();
		if (botZoneDebug != null)
		{
			botZoneDebug.Clear();
			for (int i = 0; i < navMeshPath.corners.Length - 1; i++)
			{
				botZoneDebug.AddLine("Path", navMeshPath.corners[i], navMeshPath.corners[i + 1]);
				botZoneDebug.Add("Path", navMeshPath.corners[i]);
			}
			botZoneDebug.Add("Path", navMeshPath.corners[navMeshPath.corners.Length - 1]);
			botZoneDebug.Add("Points", this.pointA.position);
			botZoneDebug.Add("Points", this.pointB.position);
		}
		Debug.LogError("Path Status: " + navMeshPath.status.ToString());
	}

	// Token: 0x040030DA RID: 12506
	[SerializeField]
	private Transform pointA;

	// Token: 0x040030DB RID: 12507
	[SerializeField]
	private Transform pointB;
}
