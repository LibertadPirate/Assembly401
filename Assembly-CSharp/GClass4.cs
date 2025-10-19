using System;
using EFT.Weather;

// Token: 0x0200009B RID: 155
public class GClass4
{
	// Token: 0x17000130 RID: 304
	// (get) Token: 0x060003C1 RID: 961 RVA: 0x00177FEE File Offset: 0x001761EE
	public static bool IsAvailable
	{
		get
		{
			return MonoBehaviourSingleton<TOD_Sky>.Instantiated || MonoBehaviourSingleton<TODSkySimple>.Instantiated;
		}
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x00177FFE File Offset: 0x001761FE
	public static void RegisterInstance(GInterface0 instance)
	{
		GClass4.Instance = instance;
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x00276CB0 File Offset: 0x00274EB0
	public static void TryForceInitialize()
	{
		if (GClass4.IsAvailable)
		{
			return;
		}
		TOD_Sky tod_Sky = GClass870.FindUnityObjectOfType<TOD_Sky>();
		if (tod_Sky != null)
		{
			tod_Sky.Awake();
			return;
		}
		TODSkySimple todskySimple = GClass870.FindUnityObjectOfType<TODSkySimple>();
		if (todskySimple != null)
		{
			todskySimple.Awake();
		}
	}

	// Token: 0x0400031F RID: 799
	public static GInterface0 Instance;
}
