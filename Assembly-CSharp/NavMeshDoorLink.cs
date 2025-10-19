using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020004FA RID: 1274
public class NavMeshDoorLink : MonoBehaviour
{
	// Token: 0x17000721 RID: 1825
	// (get) Token: 0x06002A0E RID: 10766 RVA: 0x00192991 File Offset: 0x00190B91
	// (set) Token: 0x06002A0F RID: 10767 RVA: 0x00192999 File Offset: 0x00190B99
	public float LastOpenByBotTime { get; set; }

	// Token: 0x17000722 RID: 1826
	// (get) Token: 0x06002A10 RID: 10768 RVA: 0x001929A2 File Offset: 0x00190BA2
	// (set) Token: 0x06002A11 RID: 10769 RVA: 0x001929AA File Offset: 0x00190BAA
	public float LastInteractByBotTime { get; set; }

	// Token: 0x17000723 RID: 1827
	// (get) Token: 0x06002A12 RID: 10770 RVA: 0x001929B3 File Offset: 0x00190BB3
	// (set) Token: 0x06002A13 RID: 10771 RVA: 0x001929BB File Offset: 0x00190BBB
	public Door Door { get; set; }

	// Token: 0x17000724 RID: 1828
	// (get) Token: 0x06002A14 RID: 10772 RVA: 0x001929C4 File Offset: 0x00190BC4
	public GClass365 SegmentOpen
	{
		get
		{
			if (this.gclass365_0 == null)
			{
				this.gclass365_0 = new GClass365(this.Open1, this.Open2);
			}
			return this.gclass365_0;
		}
	}

	// Token: 0x17000725 RID: 1829
	// (get) Token: 0x06002A15 RID: 10773 RVA: 0x001929EB File Offset: 0x00190BEB
	public GClass365 SegmentClose
	{
		get
		{
			if (this.gclass365_1 == null)
			{
				this.gclass365_1 = new GClass365(this.Close1, this.Close2_Normal);
			}
			return this.gclass365_1;
		}
	}

	// Token: 0x06002A16 RID: 10774 RVA: 0x0031EB08 File Offset: 0x0031CD08
	public void Awake()
	{
		this.MidOpen = (this.Open1 + this.Open2) / 2f;
		this.MidClose = (this.Close1 + this.Close2_Normal) / 2f;
	}

	// Token: 0x06002A17 RID: 10775 RVA: 0x0031EB58 File Offset: 0x0031CD58
	public void SetDoor(Door door, bool withSubscribe)
	{
		this.Door = door;
		if (this.Door != null)
		{
			this.DoorId = this.Door.Id;
		}
		if (withSubscribe && this.ShallTryInteract)
		{
			if (door.DoorState == EDoorState.Open)
			{
				NavMeshObstacle carver_Breached = this.Carver_Breached;
				this.Carver_Opened.carving = true;
				carver_Breached.carving = true;
			}
			else
			{
				NavMeshObstacle carver_Breached2 = this.Carver_Breached;
				this.Carver_Opened.carving = false;
				carver_Breached2.carving = false;
			}
			this.Door.OnDoorStateChanged += this.method_0;
		}
	}

	// Token: 0x06002A18 RID: 10776 RVA: 0x00192A12 File Offset: 0x00190C12
	public void Init(BotsController bc)
	{
		this.botsController_0 = bc;
	}

	// Token: 0x06002A19 RID: 10777 RVA: 0x00192A1B File Offset: 0x00190C1B
	public void ManualUpdate()
	{
		if (this.bool_0 && !this.Carver_Opened.carving && !this.Carver_Breached.carving)
		{
			this.method_1();
		}
	}

	// Token: 0x06002A1A RID: 10778 RVA: 0x00192A45 File Offset: 0x00190C45
	public bool ShallInteract()
	{
		return !this.ShallTryInteract || (!this.Carver_Opened.carving && !this.Carver_Breached.carving);
	}

	// Token: 0x06002A1B RID: 10779 RVA: 0x0031EBE8 File Offset: 0x0031CDE8
	public void TryCreateCrave()
	{
		Vector3 position = (this.Open1 + this.Open2) / 2f;
		Vector3 from = this.Open1 - this.Open2;
		Vector3 vector = this.Close2_Normal - this.Close1;
		Vector3 vector2 = this.Close2_Breach - this.Close1;
		Vector3 position2 = (this.Close1 + this.Close2_Normal) / 2f;
		Vector3 position3 = (this.Close1 + this.Close2_Breach) / 2f;
		GameObject gameObject = new GameObject("Carver_Opened");
		GameObject gameObject2 = new GameObject("Carver_Breached");
		GameObject gameObject3 = new GameObject("Carver_Closed");
		NavMeshObstacle navMeshObstacle = gameObject.AddComponent<NavMeshObstacle>();
		NavMeshObstacle navMeshObstacle2 = gameObject2.AddComponent<NavMeshObstacle>();
		NavMeshObstacle navMeshObstacle3 = gameObject3.AddComponent<NavMeshObstacle>();
		gameObject.transform.SetParent(base.transform);
		gameObject2.transform.SetParent(base.transform);
		gameObject3.transform.SetParent(base.transform);
		float y = 0f;
		float y2 = 0f;
		vector.y = y;
		vector2.y = y2;
		float num = Vector3.Angle(vector, Vector3.right);
		float y3 = Vector3.Angle(from, Vector3.right);
		if (vector.z < 0f)
		{
			num = 360f - num;
		}
		num = -num;
		float num2 = Vector3.Angle(vector2, Vector3.right);
		if (vector2.z < 0f)
		{
			num2 = 360f - num2;
		}
		num2 = -num2;
		gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, num, 0f));
		gameObject2.transform.rotation = Quaternion.Euler(new Vector3(0f, num2, 0f));
		gameObject3.transform.rotation = Quaternion.Euler(new Vector3(0f, y3, 0f));
		GClass810.DebugArrow(this.Close1, vector, Color.red, 2f, true);
		navMeshObstacle.size = new Vector3(vector.magnitude, 1f, 0.1f);
		navMeshObstacle2.size = new Vector3(vector2.magnitude, 1f, 0.1f);
		navMeshObstacle3.size = new Vector3(from.magnitude, 1f, 0.1f);
		gameObject.transform.position = position2;
		gameObject2.transform.position = position3;
		gameObject3.transform.position = position;
		this.Carver_Opened = navMeshObstacle;
		this.Carver_Breached = navMeshObstacle2;
		this.Carver_Closed = navMeshObstacle3;
	}

	// Token: 0x06002A1C RID: 10780 RVA: 0x0031EE80 File Offset: 0x0031D080
	public void CheckAfterCreatedCarver()
	{
		Vector3 rhs = this.Close2_Normal - this.Close1;
		Vector3 vector = this.Open2 - this.Open1;
		Vector3 vector2 = GClass855.Rotate90(vector, GClass855.SideTurn.right);
		if (vector2.sqrMagnitude <= 0f)
		{
			Debug.LogError("Door have strange collider:" + base.gameObject.name);
			return;
		}
		Vector3 a;
		if (Vector3.Dot(vector2, rhs) > 0f)
		{
			a = GClass855.NormalizeFastSelf(vector2);
		}
		else
		{
			a = GClass855.NormalizeFastSelf(-vector2);
		}
		Vector3 sourcePosition = this.Close1 + vector + a * 0.4f;
		Vector3 sourcePosition2 = this.Close1 - vector + a * 0.4f;
		this.CarveOff();
		NavMeshHit navMeshHit;
		NavMeshHit navMeshHit2;
		if (NavMesh.SamplePosition(sourcePosition, out navMeshHit, 2f, -1) && NavMesh.SamplePosition(sourcePosition2, out navMeshHit2, 2f, -1))
		{
			GClass810.DebugPoint(navMeshHit.position, Color.yellow, 0.5f, 2f, true);
			GClass810.DebugPoint(navMeshHit2.position, Color.green, 0.5f, 2f, true);
			float magnitude = (navMeshHit2.position - navMeshHit.position).magnitude;
			NavMeshPath navMeshPath = new NavMeshPath();
			if (NavMesh.CalculatePath(navMeshHit.position, navMeshHit2.position, -1, navMeshPath))
			{
				if (navMeshPath.status == NavMeshPathStatus.PathComplete)
				{
					float num = Mathf.Abs(navMeshPath.CalculatePathLength() - magnitude);
					if (num >= 4f)
					{
						Debug.LogWarning(string.Concat(new string[]
						{
							"doot hav path too long ",
							num.ToString(),
							"   ",
							this.Door.gameObject.name,
							"   id:",
							this.Door.Id
						}));
						return;
					}
					if (this.Carver_Opened != null & this.Carver_Breached != null)
					{
						Behaviour carver_Opened = this.Carver_Opened;
						this.Carver_Breached.enabled = true;
						carver_Opened.enabled = true;
						return;
					}
				}
				else
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						"doot hav path status ",
						navMeshPath.status.ToString(),
						"   ",
						this.Door.gameObject.name,
						"   id:",
						this.Door.Id
					}));
				}
			}
		}
	}

	// Token: 0x06002A1D RID: 10781 RVA: 0x0031F0F8 File Offset: 0x0031D2F8
	public void CarveOff()
	{
		if (this.Carver_Opened != null && this.Carver_Breached != null && this.Carver_Closed != null)
		{
			NavMeshObstacle carver_Breached = this.Carver_Breached;
			NavMeshObstacle carver_Closed = this.Carver_Closed;
			this.Carver_Opened.carving = false;
			carver_Closed.carving = false;
			carver_Breached.carving = false;
		}
	}

	// Token: 0x06002A1E RID: 10782 RVA: 0x0031F154 File Offset: 0x0031D354
	public void SetAllCarvers(bool val)
	{
		this.Carver_Opened.carving = val;
		this.Carver_Breached.carving = val;
		this.Carver_Closed.carving = val;
		this.Carver_Opened.enabled = val;
		this.Carver_Breached.enabled = val;
		this.Carver_Closed.enabled = val;
	}

	// Token: 0x06002A1F RID: 10783 RVA: 0x0031F1AC File Offset: 0x0031D3AC
	public void SetCoef()
	{
		this.bool_1 = true;
		if (this.Door.DoorState == EDoorState.Open)
		{
			NavGraphEditorPath connectedNavGraphOpenStatePath = this.ConnectedNavGraphOpenStatePath;
			if (connectedNavGraphOpenStatePath != null)
			{
				connectedNavGraphOpenStatePath.SetCoef(9999f);
			}
		}
		if (this.Door.DoorState == EDoorState.Shut)
		{
			NavGraphEditorPath connectedNavGraphCloseStatePath = this.ConnectedNavGraphCloseStatePath;
			if (connectedNavGraphCloseStatePath == null)
			{
				return;
			}
			connectedNavGraphCloseStatePath.SetCoef(9999f);
		}
	}

	// Token: 0x06002A20 RID: 10784 RVA: 0x00192A6E File Offset: 0x00190C6E
	public void DropCoef()
	{
		this.bool_1 = false;
		NavGraphEditorPath connectedNavGraphOpenStatePath = this.ConnectedNavGraphOpenStatePath;
		if (connectedNavGraphOpenStatePath != null)
		{
			connectedNavGraphOpenStatePath.DropCoef(9999f);
		}
		NavGraphEditorPath connectedNavGraphCloseStatePath = this.ConnectedNavGraphCloseStatePath;
		if (connectedNavGraphCloseStatePath == null)
		{
			return;
		}
		connectedNavGraphCloseStatePath.DropCoef(9999f);
	}

	// Token: 0x06002A21 RID: 10785 RVA: 0x0031F208 File Offset: 0x0031D408
	public void method_0(WorldInteractiveObject obj, EDoorState prevstate, EDoorState nextstate)
	{
		if (!this.ShallTryInteract)
		{
			return;
		}
		if (nextstate == EDoorState.Open)
		{
			this.bool_0 = true;
			this.method_1();
			return;
		}
		this.bool_0 = false;
		NavMeshObstacle carver_Breached = this.Carver_Breached;
		this.Carver_Opened.carving = false;
		carver_Breached.carving = false;
	}

	// Token: 0x06002A22 RID: 10786 RVA: 0x0031F250 File Offset: 0x0031D450
	public void method_1()
	{
		if (this.float_1 < Time.time)
		{
			this.float_1 = Time.time + 1f;
			BotOwner botOwner = this.botsController_0.ClosestBotToPoint(this.MidOpen);
			if (botOwner != null)
			{
				if ((botOwner.Position - this.MidOpen).sqrMagnitude > 4f)
				{
					this.method_2();
					return;
				}
			}
			else
			{
				this.method_2();
			}
		}
	}

	// Token: 0x06002A23 RID: 10787 RVA: 0x0031F2C4 File Offset: 0x0031D4C4
	public void method_2()
	{
		this.bool_0 = false;
		NavMeshObstacle carver_Breached = this.Carver_Breached;
		this.Carver_Opened.carving = true;
		carver_Breached.carving = true;
	}

	// Token: 0x06002A24 RID: 10788 RVA: 0x0031F2F0 File Offset: 0x0031D4F0
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Vector3 vector = this.Open1 + Vector3.up;
		Vector3 to = this.Open2 + Vector3.up;
		Gizmos.DrawLine(this.Open1, vector);
		Gizmos.DrawLine(this.Open2, to);
		Gizmos.DrawLine(vector, to);
		Gizmos.color = Color.green;
		Vector3 vector2 = this.Close1 + Vector3.up;
		Vector3 to2 = this.Close2_Normal + Vector3.up;
		Vector3 to3 = this.Close2_Breach + Vector3.up;
		Gizmos.DrawLine(this.Close1, vector2);
		Gizmos.DrawLine(this.Close2_Normal, to2);
		Gizmos.DrawLine(this.Close2_Breach, to3);
		Gizmos.DrawLine(vector2, to2);
		Gizmos.DrawLine(vector2, to3);
	}

	// Token: 0x04002194 RID: 8596
	private const float float_0 = 9999f;

	// Token: 0x04002195 RID: 8597
	public int Id;

	// Token: 0x04002196 RID: 8598
	public string DoorId;

	// Token: 0x04002197 RID: 8599
	public BotOwner Opening;

	// Token: 0x04002198 RID: 8600
	public Vector3 Close1;

	// Token: 0x04002199 RID: 8601
	public Vector3 Close2_Normal;

	// Token: 0x0400219A RID: 8602
	public Vector3 Close2_Breach;

	// Token: 0x0400219B RID: 8603
	public Vector3 FarestClosePoint;

	// Token: 0x0400219C RID: 8604
	public Vector3 Open1;

	// Token: 0x0400219D RID: 8605
	public Vector3 Open2;

	// Token: 0x0400219E RID: 8606
	public float BottomY;

	// Token: 0x0400219F RID: 8607
	public Vector3 MidOpen;

	// Token: 0x040021A0 RID: 8608
	public Vector3 MidClose;

	// Token: 0x040021A1 RID: 8609
	public NavMeshObstacle Carver_Opened;

	// Token: 0x040021A2 RID: 8610
	public NavMeshObstacle Carver_Breached;

	// Token: 0x040021A3 RID: 8611
	public NavMeshObstacle Carver_Closed;

	// Token: 0x040021A4 RID: 8612
	public bool ShallTryInteract;

	// Token: 0x040021A5 RID: 8613
	public int ConnectedNavGraphPathOpenStateId;

	// Token: 0x040021A6 RID: 8614
	public int ConnectedNavGraphPathCloseStateId;

	// Token: 0x040021A7 RID: 8615
	public NavGraphEditorPath ConnectedNavGraphOpenStatePath;

	// Token: 0x040021A8 RID: 8616
	public NavGraphEditorPath ConnectedNavGraphCloseStatePath;

	// Token: 0x040021A9 RID: 8617
	private GClass365 gclass365_0;

	// Token: 0x040021AA RID: 8618
	private GClass365 gclass365_1;

	// Token: 0x040021AB RID: 8619
	private BotsController botsController_0;

	// Token: 0x040021AC RID: 8620
	private bool bool_0;

	// Token: 0x040021AD RID: 8621
	private float float_1;

	// Token: 0x040021AE RID: 8622
	private bool bool_1;

	// Token: 0x040021AF RID: 8623
	[CompilerGenerated]
	private float float_2;

	// Token: 0x040021B0 RID: 8624
	[CompilerGenerated]
	private float float_3;

	// Token: 0x040021B1 RID: 8625
	[CompilerGenerated]
	private Door door_0;
}
