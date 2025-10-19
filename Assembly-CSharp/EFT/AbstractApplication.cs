using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using Comfort.Common;
using Diz.Jobs;
using Diz.Utils;
using EFT.Animals;
using EFT.Interactive;
using EFT.Visual;
using MultiFlare;
using UnityEngine;
using UnityEngine.Assertions;

namespace EFT
{
	// Token: 0x02000F2F RID: 3887
	[GAttribute8(-3000)]
	public abstract class AbstractApplication : MonoBehaviour
	{
		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x060079AE RID: 31150
		public abstract EUpdateQueue PlayerUpdateQueue { get; }

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x060079AF RID: 31151 RVA: 0x001C95E1 File Offset: 0x001C77E1
		// (set) Token: 0x060079B0 RID: 31152 RVA: 0x001C95E8 File Offset: 0x001C77E8
		public static bool Initialized { get; set; }

		// Token: 0x060079B1 RID: 31153 RVA: 0x004653B4 File Offset: 0x004635B4
		public virtual void Awake()
		{
			if (AbstractApplication.Initialized)
			{
				Debug.LogWarning("Application already instantiated");
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			AbstractApplication.Initialized = true;
			CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
			if (BackendConfigAbstractClass.Config == null)
			{
				BackendConfigAbstractClass.LoadApplicationConfig(new ApplicationConfigClass());
			}
			ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(AbstractApplication.Class1097.class1097_0.method_0);
			if (!Singleton<LogConfiguratorAbstractClass>.Instantiated)
			{
				Singleton<LogConfiguratorAbstractClass>.Create(this.CreateLogConfigurator());
			}
			this.Logger = new GClass718(LoggerMode.Add);
			MemoryControllerClass.Logger = new Action<string>(this.method_0);
			JobScheduler jobScheduler = base.gameObject.AddComponent<JobScheduler>();
			jobScheduler.SetTargetFrameRate(Application.targetFrameRate);
			if (BackendConfigAbstractClass.Config.LoadForceModeMultiplier > 0f)
			{
				jobScheduler.DefaultForceModeMultiplier = BackendConfigAbstractClass.Config.LoadForceModeMultiplier;
			}
			Singleton<JobScheduler>.Create(jobScheduler);
			jobScheduler.Init(BackendConfigAbstractClass.Config.Pools.ContinuationProfilerEnabled);
			Singleton<AsyncWorker>.Create(base.gameObject.AddComponent<AsyncWorker>());
			AbstractApplication.CreateTechnicalSystems();
			if (!Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Create(new BotEventHandler());
			}
			GlobalEventHandlerClass.Instance.Initialize();
			new GClass3580();
			AbstractApplication.smethod_0();
			this.Logger.LogInfo("Application awaken, updateQueue:'{0}'", new object[]
			{
				this.PlayerUpdateQueue
			});
			this.Logger.LogInfo("Assert.raiseExceptions:'{0}'", new object[]
			{
				Assert.raiseExceptions
			});
			UnityEngine.Object.DontDestroyOnLoad(this);
			if (BackendConfigAbstractClass.Config.Physics.ManualUpdate)
			{
				EFTPhysicsClass.GClass745.Enabled = true;
			}
			if (GClass1801.Validate())
			{
				this.Logger.LogInfo("Application obfuscation succeed.", Array.Empty<object>());
			}
			else
			{
				this.Logger.LogError("Application obfuscation failed, validation class name not changed.", Array.Empty<object>());
			}
			GClass1800.Run();
		}

		// Token: 0x060079B2 RID: 31154 RVA: 0x00465580 File Offset: 0x00463780
		public static void CreateTechnicalSystems()
		{
			if (AbstractApplication.bool_0)
			{
				return;
			}
			Dictionary<string, Action<GameObject>> dictionary = new Dictionary<string, Action<GameObject>>();
			dictionary.Add("muzzle", new Action<GameObject>(ComponentSystem<MuzzleManager, MuzzleSystem>.Register));
			dictionary.Add("light", new Action<GameObject>(ComponentSystem<BaseLight, BaseLightSystem>.Register));
			dictionary.Add("flicker", new Action<GameObject>(ComponentSystem<Flicker, FlickerSystem>.Register));
			dictionary.Add("lamp", new Action<GameObject>(ComponentSystem<LampController, LampSystem>.Register));
			dictionary.Add("overheat", new Action<GameObject>(ComponentSystem<WeaponPrefab, WeaponOverHeatSystem>.Register));
			dictionary.Add("bird", new Action<GameObject>(ComponentSystem<BirdCurveBrain, BirdCurveBrainSystem>.Register));
			dictionary.Add("hobo", new Action<GameObject>(ComponentSystem<DisablerCullingObjectBase, HoboCullingManager>.Register));
			dictionary.Add("floating", new Action<GameObject>(ComponentSystem<FloatingObject, FloatingObjectManager>.Register));
			GameObject gameObject = new GameObject("[Technical Systems]");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			foreach (KeyValuePair<string, Action<GameObject>> keyValuePair in dictionary)
			{
				keyValuePair.Value(gameObject);
			}
			gameObject.AddComponent<FlareScheduler>();
			AbstractApplication.bool_0 = true;
		}

		// Token: 0x060079B3 RID: 31155
		public abstract LogConfiguratorAbstractClass CreateLogConfigurator();

		// Token: 0x060079B4 RID: 31156 RVA: 0x001C95F0 File Offset: 0x001C77F0
		public static void smethod_0()
		{
			Singleton<GClass1357>.Create(GClass1357.Create(LoggerMode.Add));
		}

		// Token: 0x060079B5 RID: 31157 RVA: 0x001C95FD File Offset: 0x001C77FD
		public virtual void OnDestroy()
		{
			if (Singleton<GClass1357>.Instantiated)
			{
				Singleton<GClass1357>.Release(Singleton<GClass1357>.Instance);
			}
			if (Singleton<LogConfiguratorAbstractClass>.Instantiated)
			{
				Singleton<LogConfiguratorAbstractClass>.Instance.Shutdown();
				Singleton<LogConfiguratorAbstractClass>.Release(Singleton<LogConfiguratorAbstractClass>.Instance);
			}
			this.Destroy();
		}

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x060079B6 RID: 31158 RVA: 0x001C9631 File Offset: 0x001C7831
		// (set) Token: 0x060079B7 RID: 31159 RVA: 0x001C9639 File Offset: 0x001C7839
		public bool Destroyed { get; set; }

		// Token: 0x060079B8 RID: 31160 RVA: 0x001C9642 File Offset: 0x001C7842
		public virtual void Destroy()
		{
			this.Destroyed = true;
		}

		// Token: 0x060079B9 RID: 31161 RVA: 0x001C964B File Offset: 0x001C784B
		public virtual void FixedUpdate()
		{
			EFTPhysicsClass.FixedUpdate();
		}

		// Token: 0x060079BA RID: 31162 RVA: 0x001C9652 File Offset: 0x001C7852
		public virtual void Update()
		{
			EFTPhysicsClass.Update();
		}

		// Token: 0x060079BB RID: 31163 RVA: 0x001C9659 File Offset: 0x001C7859
		public AbstractApplication()
		{
		}

		// Token: 0x060079BC RID: 31164 RVA: 0x001C9661 File Offset: 0x001C7861
		[CompilerGenerated]
		public void method_0(string s)
		{
			this.Logger.LogDebug(s, Array.Empty<object>());
		}

		// Token: 0x04006678 RID: 26232
		public GClass718 Logger;

		// Token: 0x04006679 RID: 26233
		private static bool bool_0;

		// Token: 0x0400667A RID: 26234
		[CompilerGenerated]
		private static bool bool_1;

		// Token: 0x0400667B RID: 26235
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x0200288E RID: 10382
		[CompilerGenerated]
		[Serializable]
		public class Class1097
		{
			// Token: 0x06012098 RID: 73880 RVA: 0x0023C0C0 File Offset: 0x0023A2C0
			public bool method_0(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
			{
				return true;
			}

			// Token: 0x0400E8F4 RID: 59636
			public static readonly AbstractApplication.Class1097 class1097_0 = new AbstractApplication.Class1097();

			// Token: 0x0400E8F5 RID: 59637
			public static RemoteCertificateValidationCallback remoteCertificateValidationCallback_0;
		}
	}
}
