using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using UnityEngine;

// Token: 0x020004F0 RID: 1264
public class ThrowGrenadePlace : MonoBehaviour, IPositionPoint
{
	// Token: 0x1700071A RID: 1818
	// (get) Token: 0x060029E3 RID: 10723 RVA: 0x00192772 File Offset: 0x00190972
	public Vector3 Position
	{
		get
		{
			return this.From.position;
		}
	}

	// Token: 0x060029E4 RID: 10724 RVA: 0x0031E224 File Offset: 0x0031C424
	public AIGreanageThrowData GetData()
	{
		return new AIGreanageThrowData(this.AngleForThrow, this.ThrowForce, this.Target.position - this.From.position, this.From.position, this.Target.position, true, null);
	}

	// Token: 0x060029E5 RID: 10725 RVA: 0x0031E280 File Offset: 0x0031C480
	public void Init(IEnumerable<Door> allDoors)
	{
		if (this.HaveDoor)
		{
			ThrowGrenadePlace.Class295 @class = new ThrowGrenadePlace.Class295();
			@class.pos = this.DoorPos;
			Door door = allDoors.Aggregate(new Func<Door, Door, Door>(@class.method_0));
			if ((this.DoorPos - door.transform.position).sqrMagnitude > 1f)
			{
				GClass666.AILog("AI Place info can't find door", door);
			}
			this.Door = door;
		}
	}

	// Token: 0x060029E6 RID: 10726 RVA: 0x0031E2F4 File Offset: 0x0031C4F4
	public bool IsValid(string id, bool withSubDoor)
	{
		if (withSubDoor)
		{
			this.Door = null;
			this.HaveDoor = false;
		}
		if (this.Target.position == Vector3.zero)
		{
			Debug.LogError("Target is ZERO! Id:" + id);
			return false;
		}
		if (this.From.position == Vector3.zero)
		{
			Debug.LogError("Position is ZERO!Id:" + id);
			return false;
		}
		if (!GClass855.IsOnNavMesh(this.From.position, 0.1f))
		{
			RaycastHit raycastHit;
			if (!Physics.Raycast(this.From.position + Vector3.up * 0.1f, Vector3.down, out raycastHit, 2f, LayerMaskClass.TerrainLowPoly))
			{
				string text = "no parent";
				if (base.transform.parent != null)
				{
					text = base.transform.parent.name;
				}
				string[] array = new string[8];
				array[0] = "AHTUNG! Position not on NAV MESH! ";
				int num = 1;
				Transform from = this.From;
				array[num] = ((from != null) ? from.ToString() : null);
				array[2] = "Id:";
				array[3] = id;
				array[4] = " by:";
				array[5] = base.gameObject.name;
				array[6] = "   par: ";
				array[7] = text;
				Debug.LogError(string.Concat(array));
				return false;
			}
			this.From.position = raycastHit.point;
		}
		Debug.Log("GrenadeForce: " + this.GrenadeForce.ToString() + "    GrenadeMass:" + this.GrenadeMass.ToString());
		float maxPower = this.GrenadeForce / this.GrenadeMass;
		AIGreanageThrowData aigreanageThrowData = null;
		List<AIGreanageThrowData> list = new List<AIGreanageThrowData>();
		foreach (object obj in Enum.GetValues(typeof(AIGreandeAng)))
		{
			AIGreandeAng greandeAng = (AIGreandeAng)obj;
			AIGreanageThrowData aigreanageThrowData2 = GClass577.CanThrowGrenade2(this.From.position + this.vector3_0, this.Target.position, maxPower, greandeAng, -1f, 0.5f);
			if (aigreanageThrowData2.CanThrow)
			{
				aigreanageThrowData = aigreanageThrowData2;
				break;
			}
			list.Add(aigreanageThrowData2);
		}
		if (aigreanageThrowData == null)
		{
			foreach (AIGreanageThrowData aigreanageThrowData3 in list)
			{
				if (withSubDoor)
				{
					Door door = this.method_0(aigreanageThrowData3);
					if (door != null)
					{
						this.Door = door;
						Debug.LogWarning("DOOR hit data:   CanThrow:" + aigreanageThrowData3.Ang.ToString());
						break;
					}
				}
			}
			this.HaveDoor = (this.Door != null);
			if (this.HaveDoor)
			{
				this.DoorPos = this.Door.transform.position;
			}
			return false;
		}
		this.IsOk = true;
		this.AngleForThrow = aigreanageThrowData.Ang;
		this.ThrowForce = aigreanageThrowData.Force;
		return true;
	}

	// Token: 0x060029E7 RID: 10727 RVA: 0x0019277F File Offset: 0x0019097F
	public void OnDrawGizmosSelected()
	{
		this.DrawGizmos();
	}

	// Token: 0x060029E8 RID: 10728 RVA: 0x0031E60C File Offset: 0x0031C80C
	public void DrawGizmos()
	{
		Color color = new Color(0.5f, 0.9f, 0.1f);
		Gizmos.color = (this.IsOk ? color : Color.red);
		Gizmos.DrawSphere(this.From.position, 0.5f);
		Gizmos.color = (this.IsOk ? color : Color.red);
		Gizmos.DrawSphere(this.From.position + this.vector3_0, 0.3f);
		Gizmos.color = (this.IsOk ? new Color(0.1f, 0.8f, 0.5f) : Color.red);
		Gizmos.DrawSphere(this.Target.position, 0.5f);
		Vector3 d = this.Target.position - this.From.position;
		if (d.sqrMagnitude > 0.1f)
		{
			Vector3 position = this.From.position + this.vector3_0;
			Vector3 a = GClass855.RotateVectorOnAngToZ(d, this.AngleForThrow);
			GClass810.DrawArrow(position, a * 2f);
		}
	}

	// Token: 0x060029E9 RID: 10729 RVA: 0x00192787 File Offset: 0x00190987
	public bool IsNowValid()
	{
		return this.IsOk && (!this.HaveDoor || this.Door.DoorState == EDoorState.Open);
	}

	// Token: 0x060029EA RID: 10730 RVA: 0x0031E728 File Offset: 0x0031C928
	public Door method_0(AIGreanageThrowData aiGreandeOutData)
	{
		GameObject hitsObject = aiGreandeOutData.HitsObject;
		if (hitsObject == null)
		{
			return null;
		}
		Door component = hitsObject.GetComponent<Door>();
		string str = "DOOR   0out hit data:";
		GameObject gameObject = hitsObject;
		Debug.Log(str + ((gameObject != null) ? gameObject.ToString() : null) + "   CanThrow:" + aiGreandeOutData.CanThrow.ToString());
		if (component != null)
		{
			return component;
		}
		Transform parent = hitsObject.transform.parent;
		if (parent != null)
		{
			component = parent.GetComponent<Door>();
			if (component != null)
			{
				return component;
			}
		}
		return null;
	}

	// Token: 0x04002174 RID: 8564
	public float GrenadeMass = 0.6f;

	// Token: 0x04002175 RID: 8565
	public float GrenadeForce = 11f;

	// Token: 0x04002176 RID: 8566
	public Transform From;

	// Token: 0x04002177 RID: 8567
	public Transform Target;

	// Token: 0x04002178 RID: 8568
	public float AngleForThrow = 45f;

	// Token: 0x04002179 RID: 8569
	public float ThrowForce = 45f;

	// Token: 0x0400217A RID: 8570
	public Door Door;

	// Token: 0x0400217B RID: 8571
	public bool IsOk;

	// Token: 0x0400217C RID: 8572
	public Vector3 DoorPos;

	// Token: 0x0400217D RID: 8573
	public bool HaveDoor;

	// Token: 0x0400217E RID: 8574
	private readonly Vector3 vector3_0 = new Vector3(0f, 1.5f, 0f);

	// Token: 0x020022F0 RID: 8944
	[CompilerGenerated]
	public class Class295
	{
		// Token: 0x06010F73 RID: 69491 RVA: 0x00646F68 File Offset: 0x00645168
		public Door method_0(Door x1, Door x2)
		{
			if ((x1.transform.position - this.pos).sqrMagnitude > (x2.transform.position - this.pos).sqrMagnitude)
			{
				return x2;
			}
			return x1;
		}

		// Token: 0x0400D211 RID: 53777
		public Vector3 pos;
	}
}
