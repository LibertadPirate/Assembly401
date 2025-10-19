using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020005EF RID: 1519
public class PhysicsCustomOverlapBoxSimulationTest : MonoBehaviour
{
	// Token: 0x06003159 RID: 12633 RVA: 0x003363E0 File Offset: 0x003345E0
	public void Awake()
	{
		Physics.simulationMode = SimulationMode.Script;
		Physics.autoSyncTransforms = false;
		Physics2D.simulationMode = SimulationMode2D.Script;
		Physics2D.autoSyncTransforms = false;
		this.boxCollider_0 = UnityEngine.Object.FindObjectsOfType<BoxCollider>().Where(new Func<BoxCollider, bool>(this.method_2)).ToArray<BoxCollider>();
		this.gclass742_0 = new GClass742();
		this.transform_0 = this._tester.transform;
	}

	// Token: 0x0600315A RID: 12634 RVA: 0x00336444 File Offset: 0x00334644
	public void Start()
	{
		this.dictionary_0 = new Dictionary<Collider, PhysicsCustomOverlapBoxSimulationTest.BoxColliderGizmoDrawer>();
		this.boxColliderGizmoDrawer_0 = new PhysicsCustomOverlapBoxSimulationTest.BoxColliderGizmoDrawer[this.boxCollider_0.Length];
		this.collider_0 = new Collider[this.boxCollider_0.Length];
		for (int i = 0; i < this.boxCollider_0.Length; i++)
		{
			BoxCollider boxCollider = this.boxCollider_0[i];
			this.gclass742_0.RegisterCollider(boxCollider);
			PhysicsCustomOverlapBoxSimulationTest.BoxColliderGizmoDrawer boxColliderGizmoDrawer = boxCollider.gameObject.AddComponent<PhysicsCustomOverlapBoxSimulationTest.BoxColliderGizmoDrawer>();
			boxColliderGizmoDrawer.Collider = boxCollider;
			boxColliderGizmoDrawer.Tester = this._tester;
			boxColliderGizmoDrawer.AllowSimulatePhysics = new Func<bool>(this.method_3);
			this.dictionary_0[boxCollider] = boxColliderGizmoDrawer;
			this.boxColliderGizmoDrawer_0[i] = boxColliderGizmoDrawer;
		}
		this.collider_1 = new Collider[1][];
		this.collider_1[0] = new Collider[this.boxCollider_0.Length];
		Physics.SyncTransforms();
		base.StartCoroutine(this.method_0());
	}

	// Token: 0x0600315B RID: 12635 RVA: 0x001978B9 File Offset: 0x00195AB9
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			this.bool_0 = true;
		}
		if (this._manualMode)
		{
			return;
		}
		if (this._simulateTriggers)
		{
			Physics.Simulate(Time.deltaTime);
		}
	}

	// Token: 0x0600315C RID: 12636 RVA: 0x001978E6 File Offset: 0x00195AE6
	public void OnDestroy()
	{
		this.gclass742_0.Dispose();
		this.gclass742_0 = null;
	}

	// Token: 0x0600315D RID: 12637 RVA: 0x001978FA File Offset: 0x00195AFA
	public IEnumerator method_0()
	{
		PhysicsCustomOverlapBoxSimulationTest.Class420 @class = new PhysicsCustomOverlapBoxSimulationTest.Class420(0);
		@class.physicsCustomOverlapBoxSimulationTest_0 = this;
		return @class;
	}

	// Token: 0x0600315E RID: 12638 RVA: 0x00336528 File Offset: 0x00334728
	public void method_1(int count, Collider[] result)
	{
		for (int i = 0; i < this.boxColliderGizmoDrawer_0.Length; i++)
		{
			this.boxColliderGizmoDrawer_0[i].IsOverlapDetected = false;
		}
		for (int j = 0; j < count; j++)
		{
			this.dictionary_0[result[j]].IsOverlapDetected = true;
		}
	}

	// Token: 0x06003160 RID: 12640 RVA: 0x00197911 File Offset: 0x00195B11
	[CompilerGenerated]
	public bool method_2(BoxCollider col)
	{
		return col != this._tester;
	}

	// Token: 0x06003161 RID: 12641 RVA: 0x0019791F File Offset: 0x00195B1F
	[CompilerGenerated]
	public bool method_3()
	{
		return this._simulateTriggers;
	}

	// Token: 0x0400270A RID: 9994
	[SerializeField]
	private BoxCollider _tester;

	// Token: 0x0400270B RID: 9995
	[SerializeField]
	private LayerMask _layerMask;

	// Token: 0x0400270C RID: 9996
	[SerializeField]
	private bool _manualMode;

	// Token: 0x0400270D RID: 9997
	[SerializeField]
	private bool _simulateTriggers;

	// Token: 0x0400270E RID: 9998
	private BoxCollider[] boxCollider_0;

	// Token: 0x0400270F RID: 9999
	private Dictionary<Collider, PhysicsCustomOverlapBoxSimulationTest.BoxColliderGizmoDrawer> dictionary_0;

	// Token: 0x04002710 RID: 10000
	private PhysicsCustomOverlapBoxSimulationTest.BoxColliderGizmoDrawer[] boxColliderGizmoDrawer_0;

	// Token: 0x04002711 RID: 10001
	private GClass742 gclass742_0;

	// Token: 0x04002712 RID: 10002
	private Collider[] collider_0;

	// Token: 0x04002713 RID: 10003
	private Collider[][] collider_1;

	// Token: 0x04002714 RID: 10004
	private Transform transform_0;

	// Token: 0x04002715 RID: 10005
	private bool bool_0;

	// Token: 0x020023BA RID: 9146
	public class BoxColliderGizmoDrawer : MonoBehaviour
	{
		// Token: 0x060111ED RID: 70125 RVA: 0x00650858 File Offset: 0x0064EA58
		public void OnDrawGizmos()
		{
			if (!this.AllowSimulatePhysics())
			{
				this.IsTriggerDetected = this.IsOverlapDetected;
			}
			if (this.IsOverlapDetected && this.IsTriggerDetected)
			{
				Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
			}
			else if (this.IsOverlapDetected && !this.IsTriggerDetected)
			{
				Gizmos.color = new Color(1f, 0f, 0f, 0.1f);
			}
			else if (!this.IsOverlapDetected && this.IsTriggerDetected)
			{
				Gizmos.color = new Color(0f, 1f, 0f, 0.1f);
			}
			else
			{
				Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
			}
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawCube(this.Collider.center, this.Collider.size);
			if (this.AllowSimulatePhysics() && this.IsTriggerDetectedPrevFrame != this.IsOverlapDetected)
			{
				Debug.LogError(string.Format("Incorrect calculation IsTriggerDetected={0} IsOverlapDetected={1}", this.IsTriggerDetectedPrevFrame, this.IsOverlapDetected));
			}
			this.IsTriggerDetectedPrevFrame = this.IsTriggerDetected;
		}

		// Token: 0x060111EE RID: 70126 RVA: 0x00231FD2 File Offset: 0x002301D2
		public void OnTriggerEnter(Collider other)
		{
			if (other != this.Tester)
			{
				return;
			}
			this.IsTriggerDetected = true;
		}

		// Token: 0x060111EF RID: 70127 RVA: 0x00231FEA File Offset: 0x002301EA
		public void OnTriggerExit(Collider other)
		{
			if (other != this.Tester)
			{
				return;
			}
			this.IsTriggerDetected = false;
		}

		// Token: 0x0400D531 RID: 54577
		public BoxCollider Tester;

		// Token: 0x0400D532 RID: 54578
		public BoxCollider Collider;

		// Token: 0x0400D533 RID: 54579
		public bool IsOverlapDetected;

		// Token: 0x0400D534 RID: 54580
		public bool IsTriggerDetected;

		// Token: 0x0400D535 RID: 54581
		public bool IsTriggerDetectedPrevFrame;

		// Token: 0x0400D536 RID: 54582
		public Func<bool> AllowSimulatePhysics;
	}
}
