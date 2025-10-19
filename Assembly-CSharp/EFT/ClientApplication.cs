using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using NVIDIA;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200121A RID: 4634
	[GAttribute8(-800)]
	public abstract class ClientApplication<T> : AbstractApplication where T : class, IBackEndSession
	{
		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x0600916A RID: 37226 RVA: 0x001D97F9 File Offset: 0x001D79F9
		public override EUpdateQueue PlayerUpdateQueue
		{
			get
			{
				return EUpdateQueue.Update;
			}
		}

		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x0600916B RID: 37227 RVA: 0x004B0F8C File Offset: 0x004AF18C
		public T Session
		{
			get
			{
				IBackendInterface<T> clientBackEnd = this.ClientBackEnd;
				T result;
				if ((result = ((clientBackEnd != null) ? clientBackEnd.Session : default(T))) == null)
				{
					result = default(T);
				}
				return result;
			}
		}

		// Token: 0x0600916C RID: 37228 RVA: 0x001D97FC File Offset: 0x001D79FC
		public override LogConfiguratorAbstractClass CreateLogConfigurator()
		{
			return GClass733.Create(false);
		}

		// Token: 0x0600916D RID: 37229 RVA: 0x001D9804 File Offset: 0x001D7A04
		public override void Awake()
		{
			base.Awake();
			Singleton<ClientApplication<T>>.Create(this);
		}

		// Token: 0x0600916E RID: 37230 RVA: 0x001D9812 File Offset: 0x001D7A12
		public void Start()
		{
			this.StartTask().HandleExceptions();
		}

		// Token: 0x0600916F RID: 37231 RVA: 0x004B0FC8 File Offset: 0x004AF1C8
		public virtual Task StartTask()
		{
			ClientApplication<T>.Struct354 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.clientApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ClientApplication<T>.Struct354>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009170 RID: 37232 RVA: 0x001D981F File Offset: 0x001D7A1F
		public T GetClientBackEndSession()
		{
			return this.Session;
		}

		// Token: 0x06009171 RID: 37233 RVA: 0x001D9827 File Offset: 0x001D7A27
		public IEnumerator CheckNVidiaReflexAvailability()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			Reflex.NvReflex_Status nvReflex_Status;
			bool flag = GClass3692.IsReflexAvailable(out nvReflex_Status);
			this.Logger.LogInfo((!flag) ? string.Format("NVIDIA Reflex not available on this machine, Status: {0}.", nvReflex_Status) : string.Format("NVIDIA Reflex is available on this machine, Status: {0}.", nvReflex_Status), Array.Empty<object>());
			yield return new WaitForEndOfFrame();
			Reflex component = base.gameObject.GetComponent<Reflex>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			yield break;
		}

		// Token: 0x06009172 RID: 37234 RVA: 0x001D9836 File Offset: 0x001D7A36
		public virtual void Init(IAssetsManager assetsManager, InputTree inputTree)
		{
			AssetsManagerSingletonClass.Manager = assetsManager;
			this._inputTree = inputTree;
			UnityEngine.Object.DontDestroyOnLoad(this._inputTree.gameObject);
		}

		// Token: 0x06009173 RID: 37235 RVA: 0x001D9855 File Offset: 0x001D7A55
		public virtual void LateUpdate()
		{
			SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
			if (instance == null)
			{
				return;
			}
			instance.Graphics.Controller.CheckAltEnter();
		}

		// Token: 0x06009174 RID: 37236 RVA: 0x001D9870 File Offset: 0x001D7A70
		public override void OnDestroy()
		{
			if (!Singleton<ClientApplication<T>>.TryRelease(this))
			{
				return;
			}
			base.OnDestroy();
			this.DestroyApplication();
		}

		// Token: 0x06009175 RID: 37237 RVA: 0x004B100C File Offset: 0x004AF20C
		public virtual void DestroyApplication()
		{
			Class2723 @class = Interlocked.Exchange<Class2723>(ref this.class2723_0, null);
			if (@class != null)
			{
				Singleton<Class2723>.Release(null);
				@class.method_2().HandleExceptions();
			}
		}

		// Token: 0x06009176 RID: 37238 RVA: 0x004B103C File Offset: 0x004AF23C
		public void OnApplicationFocus(bool hasFocus)
		{
			if (hasFocus)
			{
				Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.High;
				SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
				if (instance != null)
				{
					instance.Graphics.Controller.CheckAltTab();
				}
			}
			if (hasFocus)
			{
				MetricsCollectorClass instance2 = Singleton<MetricsCollectorClass>.Instance;
				if (instance2 == null)
				{
					return;
				}
				instance2.TryResumeFrameRelatedMetrics(GClass14.EPauseReason.AltTab);
				return;
			}
			else
			{
				MetricsCollectorClass instance3 = Singleton<MetricsCollectorClass>.Instance;
				if (instance3 == null)
				{
					return;
				}
				instance3.TryPauseFrameRelatedMetrics(GClass14.EPauseReason.AltTab);
				return;
			}
		}

		// Token: 0x06009177 RID: 37239 RVA: 0x001D9887 File Offset: 0x001D7A87
		public ClientApplication()
		{
		}

		// Token: 0x040079B6 RID: 31158
		protected IBackendInterface<T> ClientBackEnd;

		// Token: 0x040079B7 RID: 31159
		protected InputTree _inputTree;

		// Token: 0x040079B8 RID: 31160
		protected BundleLockClass BundleLock;

		// Token: 0x040079B9 RID: 31161
		private Class2723 class2723_0;

		// Token: 0x040079BA RID: 31162
		private PerfHelperWrapper perfHelperWrapper_0;
	}
}
