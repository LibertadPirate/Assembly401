using System;
using UnityEngine;

// Token: 0x0200054F RID: 1359
[ExecuteInEditMode]
public class CheatShotLogVisualizer : MonoBehaviour
{
	// Token: 0x06002C4E RID: 11342 RVA: 0x00326910 File Offset: 0x00324B10
	public static CheatShotLogVisualizer Create(string name, Vector3 aggressorPosition, Vector3 shotDirection, Vector3 shotStart, Vector3 shotEnd, Vector3 victimPosition, Vector3 victimPartPosition, string bodyPart, Vector3[] collisions, Vector3[] invalidCollisions)
	{
		CheatShotLogVisualizer cheatShotLogVisualizer = new GameObject("MISS_SHOT_INFO " + name)
		{
			transform = 
			{
				position = aggressorPosition
			}
		}.AddComponent<CheatShotLogVisualizer>();
		cheatShotLogVisualizer.Init(aggressorPosition, shotDirection, shotStart, shotEnd, victimPosition, victimPartPosition, bodyPart, collisions, invalidCollisions);
		return cheatShotLogVisualizer;
	}

	// Token: 0x06002C4F RID: 11343 RVA: 0x00326954 File Offset: 0x00324B54
	public void Init(Vector3 aggressorPosition, Vector3 shotDirection, Vector3 shotStart, Vector3 shotEnd, Vector3 victimPosition, Vector3 victimPartPosition, string bodyPart, Vector3[] collisions, Vector3[] invalidCollisions)
	{
		this.vector3_0 = aggressorPosition;
		this.vector3_1 = shotStart;
		this.vector3_2 = shotEnd;
		this.vector3_3 = victimPosition;
		this.vector3_4 = victimPartPosition;
		this.string_0 = bodyPart;
		this.vector3_5 = collisions;
		this.vector3_6 = invalidCollisions;
		this.float_0 = Vector3.Distance(this.vector3_1, this.vector3_2);
		Debug.Log("CheatShotLogVisualizer created, shot distance: " + this.float_0.ToString(), base.gameObject);
	}

	// Token: 0x0400233F RID: 9023
	private Vector3 vector3_0;

	// Token: 0x04002340 RID: 9024
	private Vector3 vector3_1;

	// Token: 0x04002341 RID: 9025
	private Vector3 vector3_2;

	// Token: 0x04002342 RID: 9026
	private Vector3 vector3_3;

	// Token: 0x04002343 RID: 9027
	private Vector3 vector3_4;

	// Token: 0x04002344 RID: 9028
	private string string_0;

	// Token: 0x04002345 RID: 9029
	private Vector3[] vector3_5;

	// Token: 0x04002346 RID: 9030
	private Vector3[] vector3_6;

	// Token: 0x04002347 RID: 9031
	private float float_0;

	// Token: 0x04002348 RID: 9032
	[SerializeField]
	private float _radius1 = 0.025f;

	// Token: 0x04002349 RID: 9033
	[SerializeField]
	private float _radius2 = 0.00625f;

	// Token: 0x0400234A RID: 9034
	[SerializeField]
	private float _radius3 = 0.00625f;
}
