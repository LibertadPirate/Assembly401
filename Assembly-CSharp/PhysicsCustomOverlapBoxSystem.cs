using System;
using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020005F0 RID: 1520
public class PhysicsCustomOverlapBoxSystem : MonoBehaviour
{
	// Token: 0x17000832 RID: 2098
	// (get) Token: 0x06003162 RID: 12642 RVA: 0x00197927 File Offset: 0x00195B27
	public static PhysicsCustomOverlapBoxSystem Instance
	{
		get
		{
			if (PhysicsCustomOverlapBoxSystem.physicsCustomOverlapBoxSystem_0 == null)
			{
				GameObject gameObject = new GameObject("[PhysicsCustomOverlapBoxSystem]");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				PhysicsCustomOverlapBoxSystem.physicsCustomOverlapBoxSystem_0 = gameObject.AddComponent<PhysicsCustomOverlapBoxSystem>();
				gameObject.AddComponent<PhysicsCustomOverlapBoxSystem.PhysicsCustomOverlapBoxSystemScheduler>();
				gameObject.AddComponent<PhysicsCustomOverlapBoxSystem.PhysicsCustomOverlapBoxSystemHandleResult>();
			}
			return PhysicsCustomOverlapBoxSystem.physicsCustomOverlapBoxSystem_0;
		}
	}

	// Token: 0x06003163 RID: 12643 RVA: 0x00197963 File Offset: 0x00195B63
	public void Awake()
	{
		this.list_0 = new List<GClass742>(16);
		this.list_1 = new List<GClass742>(16);
		this.gstruct34_0 = Array.Empty<GClass742.GStruct34>();
	}

	// Token: 0x06003164 RID: 12644 RVA: 0x0019798A File Offset: 0x00195B8A
	public void RegisterSearcher(GClass742 searcher)
	{
		if (this.list_0.Contains(searcher))
		{
			return;
		}
		this.list_0.Add(searcher);
	}

	// Token: 0x06003165 RID: 12645 RVA: 0x001979A7 File Offset: 0x00195BA7
	public void UnregisterSearcher(GClass742 searcher)
	{
		if (!this.list_0.Contains(searcher))
		{
			return;
		}
		this.list_1.Add(searcher);
		this.list_0.Remove(searcher);
	}

	// Token: 0x06003166 RID: 12646 RVA: 0x00336578 File Offset: 0x00334778
	public void method_0()
	{
		for (int i = 0; i < this.gstruct34_0.Length; i++)
		{
			if (this.gstruct34_0[i].CommandsCount != 0)
			{
				try
				{
					this.gstruct34_0[i].Searcher.WaitScheduleComplete(this.gstruct34_0[i]);
				}
				catch (Exception innerException)
				{
					Debug.LogException(new Exception("Failed wait scheduled jobs complete", innerException));
				}
				finally
				{
					this.gstruct34_0[i].Dispose();
					this.gstruct34_0[i] = default(GClass742.GStruct34);
				}
			}
		}
		this.method_2();
	}

	// Token: 0x06003167 RID: 12647 RVA: 0x0033662C File Offset: 0x0033482C
	public void method_1()
	{
		if (this.gstruct34_0.Length != this.list_0.Count)
		{
			Array.Resize<GClass742.GStruct34>(ref this.gstruct34_0, this.list_0.Count);
		}
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.gstruct34_0[i] = this.list_0[i].Schedule();
		}
		JobHandle.ScheduleBatchedJobs();
	}

	// Token: 0x06003168 RID: 12648 RVA: 0x0033669C File Offset: 0x0033489C
	public void method_2()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		foreach (GClass742 gclass in this.list_1)
		{
			gclass.Clear();
		}
		this.list_1.Clear();
		if (this.list_0.Count == 0)
		{
			GClass742.PARAMS_INDEX_COUNTER = 0;
		}
	}

	// Token: 0x06003169 RID: 12649 RVA: 0x0033671C File Offset: 0x0033491C
	public void OnDestroy()
	{
		if (this.list_0 == null)
		{
			return;
		}
		foreach (GClass742 searcher in this.list_0.ToArray())
		{
			this.UnregisterSearcher(searcher);
		}
		this.method_0();
		this.list_0.Clear();
		this.list_1.Clear();
		this.gstruct34_0 = null;
	}

	// Token: 0x04002716 RID: 10006
	private const int int_0 = 16;

	// Token: 0x04002717 RID: 10007
	private static PhysicsCustomOverlapBoxSystem physicsCustomOverlapBoxSystem_0;

	// Token: 0x04002718 RID: 10008
	private GClass742.GStruct34[] gstruct34_0;

	// Token: 0x04002719 RID: 10009
	private List<GClass742> list_0;

	// Token: 0x0400271A RID: 10010
	private List<GClass742> list_1;

	// Token: 0x0400271B RID: 10011
	[Header("Debug")]
	public int SearcherCount;

	// Token: 0x0400271C RID: 10012
	public int TotalTriggersCount;

	// Token: 0x020023BC RID: 9148
	[DefaultExecutionOrder(5000)]
	public class PhysicsCustomOverlapBoxSystemScheduler : MonoBehaviour
	{
		// Token: 0x060111F7 RID: 70135 RVA: 0x00232032 File Offset: 0x00230232
		public void Awake()
		{
			this.physicsCustomOverlapBoxSystem_0 = base.GetComponent<PhysicsCustomOverlapBoxSystem>();
		}

		// Token: 0x060111F8 RID: 70136 RVA: 0x00232040 File Offset: 0x00230240
		public void LateUpdate()
		{
			this.physicsCustomOverlapBoxSystem_0.method_1();
		}

		// Token: 0x0400D53B RID: 54587
		private PhysicsCustomOverlapBoxSystem physicsCustomOverlapBoxSystem_0;
	}

	// Token: 0x020023BD RID: 9149
	[DefaultExecutionOrder(-5000)]
	public class PhysicsCustomOverlapBoxSystemHandleResult : MonoBehaviour
	{
		// Token: 0x060111FA RID: 70138 RVA: 0x00232055 File Offset: 0x00230255
		public void Awake()
		{
			this.physicsCustomOverlapBoxSystem_0 = base.GetComponent<PhysicsCustomOverlapBoxSystem>();
		}

		// Token: 0x060111FB RID: 70139 RVA: 0x00232063 File Offset: 0x00230263
		public void Update()
		{
			this.physicsCustomOverlapBoxSystem_0.method_0();
		}

		// Token: 0x0400D53C RID: 54588
		private PhysicsCustomOverlapBoxSystem physicsCustomOverlapBoxSystem_0;
	}
}
