using System;
using EFT;
using UnityEngine;

// Token: 0x020007F0 RID: 2032
public class DataSenderControl : MonoBehaviour
{
	// Token: 0x17000A5D RID: 2653
	// (get) Token: 0x060042E3 RID: 17123 RVA: 0x001A4277 File Offset: 0x001A2477
	public ClientPlayer ClientPlayer_0
	{
		get
		{
			if (this.clientPlayer_0 == null)
			{
				this.clientPlayer_0 = UnityEngine.Object.FindObjectOfType<ClientPlayer>();
			}
			return this.clientPlayer_0;
		}
	}

	// Token: 0x060042E4 RID: 17124 RVA: 0x00377500 File Offset: 0x00375700
	public static void Add()
	{
		GClass852.Add<DataSenderControl>(false);
		Debug.Log("DataSenderControl switch key: " + KeyCode.F5.ToString());
	}

	// Token: 0x060042E5 RID: 17125 RVA: 0x001A4298 File Offset: 0x001A2498
	public static void Remove()
	{
		GClass852.Remove<DataSenderControl>();
	}

	// Token: 0x060042E6 RID: 17126 RVA: 0x00377538 File Offset: 0x00375738
	public void Update()
	{
		if (Input.GetKeyUp(KeyCode.F5))
		{
			ClientPlayer.GClass2351 gclass = (ClientPlayer.GClass2351)this.ClientPlayer_0.GetDataSender();
			gclass.PreventDispatch = !gclass.PreventDispatch;
			Debug.LogFormat("dataSender.PreventDispatch = {0}", new object[]
			{
				gclass.PreventDispatch
			});
		}
		this.clientPlayer_0 != null;
	}

	// Token: 0x040036A7 RID: 13991
	private const KeyCode keyCode_0 = KeyCode.F5;

	// Token: 0x040036A8 RID: 13992
	private ClientPlayer clientPlayer_0;
}
