using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.EnvironmentEffect;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000597 RID: 1431
public class EnvironmentManagerBase : MonoBehaviour
{
	// Token: 0x170007F5 RID: 2037
	// (get) Token: 0x06002E9C RID: 11932 RVA: 0x001959FD File Offset: 0x00193BFD
	public static EnvironmentManagerBase Instance
	{
		get
		{
			return EnvironmentManagerBase._instance;
		}
	}

	// Token: 0x06002E9D RID: 11933 RVA: 0x00195A04 File Offset: 0x00193C04
	public void Awake()
	{
		this.Init();
	}

	// Token: 0x06002E9E RID: 11934 RVA: 0x00195A0C File Offset: 0x00193C0C
	public virtual void OnDestroy()
	{
		if (this.cancellationTokenSource_0 != null)
		{
			this.cancellationTokenSource_0.Cancel();
		}
	}

	// Token: 0x06002E9F RID: 11935 RVA: 0x00195A21 File Offset: 0x00193C21
	public virtual void Init()
	{
		this.cancellationTokenSource_0 = new CancellationTokenSource();
		EnvironmentManagerBase._instance = this;
		this.InitIndoors();
		this.method_0().HandleExceptions();
		this.bool_0 = (this._rootTriggerGroup != null);
		this.bool_1 = true;
	}

	// Token: 0x06002EA0 RID: 11936 RVA: 0x00195A5E File Offset: 0x00193C5E
	public void InitIndoors()
	{
		this._rootTriggerGroup = base.gameObject.GetComponentInChildren<TriggerGroup>();
	}

	// Token: 0x06002EA1 RID: 11937 RVA: 0x0032DD20 File Offset: 0x0032BF20
	public Task method_0()
	{
		EnvironmentManagerBase.Struct71 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.environmentManagerBase_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<EnvironmentManagerBase.Struct71>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06002EA2 RID: 11938 RVA: 0x00195A71 File Offset: 0x00193C71
	[CanBeNull]
	public IndoorTrigger method_1(Vector3 pos)
	{
		if (!this.bool_0)
		{
			return null;
		}
		return this._rootTriggerGroup.Check(pos);
	}

	// Token: 0x06002EA3 RID: 11939 RVA: 0x0032DD64 File Offset: 0x0032BF64
	public int TryFindEnvironmentIdByPos(Vector3 pos)
	{
		if (!this.bool_0)
		{
			return 0;
		}
		IndoorTrigger indoorTrigger = this._rootTriggerGroup.Check(pos);
		if (indoorTrigger == null)
		{
			return 0;
		}
		return indoorTrigger.AreaAutoId;
	}

	// Token: 0x06002EA4 RID: 11940 RVA: 0x00195A89 File Offset: 0x00193C89
	public virtual void SetTriggerForPlayer(IPlayer player, IndoorTrigger trigger)
	{
		player.AIData.SetEnvironment(trigger);
	}

	// Token: 0x06002EA5 RID: 11941 RVA: 0x00195A97 File Offset: 0x00193C97
	public void Stop()
	{
		this.bool_1 = false;
	}

	// Token: 0x040024D4 RID: 9428
	protected Dictionary<int, IndoorTrigger> _cachedPlayerTrigger = new Dictionary<int, IndoorTrigger>();

	// Token: 0x040024D5 RID: 9429
	protected TriggerGroup _rootTriggerGroup;

	// Token: 0x040024D6 RID: 9430
	private bool bool_0;

	// Token: 0x040024D7 RID: 9431
	private bool bool_1 = true;

	// Token: 0x040024D8 RID: 9432
	private CancellationTokenSource cancellationTokenSource_0;

	// Token: 0x040024D9 RID: 9433
	protected static EnvironmentManagerBase _instance;

	// Token: 0x02002371 RID: 9073
	public interface GInterface24
	{
		// Token: 0x060110C9 RID: 69833
		void Reinit();

		// Token: 0x060110CA RID: 69834
		IndoorTrigger Check(Vector3 pos);
	}
}
