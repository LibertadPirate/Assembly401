using System;
using UnityEngine;

// Token: 0x0200128D RID: 4749
public class Class1650
{
	// Token: 0x06009722 RID: 38690 RVA: 0x001DC5F4 File Offset: 0x001DA7F4
	public static Class1650 smethod_0(Class1650.Interface12 session)
	{
		Class1650 @class = new Class1650();
		@class.Interface12_0 = session;
		@class.method_0();
		return @class;
	}

	// Token: 0x06009723 RID: 38691 RVA: 0x001DC608 File Offset: 0x001DA808
	public void method_0()
	{
		Debug.Log("register OnConnect");
		GClass3064.Default.AddMessageListener(1, new Action<GStruct416>(this.method_3));
		GClass3064.Default.AddMessageListener(5, new Action<GStruct416>(this.method_6));
	}

	// Token: 0x06009724 RID: 38692 RVA: 0x004C1DA4 File Offset: 0x004BFFA4
	public void method_1(GClass3070 configuration, string address, int port)
	{
		GClass3064.Default.Configure(configuration);
		Debug.Log(string.Concat(new string[]
		{
			"Connecting to ",
			address,
			":",
			port.ToString(),
			"..."
		}));
		GClass3064.Default.Connect(address, port);
	}

	// Token: 0x06009725 RID: 38693 RVA: 0x001DC642 File Offset: 0x001DA842
	public void method_2()
	{
	}

	// Token: 0x06009726 RID: 38694 RVA: 0x004C1E00 File Offset: 0x004C0000
	public void method_3(GStruct416 message)
	{
		GClass3071 connection = message.Connection;
		Debug.LogFormat("OnConnect: hostId:{0}, connectionId:{1}", new object[]
		{
			connection.HostIndex,
			connection.ConnectionIndex
		});
		this.Interface12_0.OnConnect(connection);
	}

	// Token: 0x06009727 RID: 38695 RVA: 0x001DC644 File Offset: 0x001DA844
	public void method_4(GStruct416 message)
	{
		Debug.Log("MsgType.Ready");
	}

	// Token: 0x06009728 RID: 38696 RVA: 0x001DC650 File Offset: 0x001DA850
	public void method_5(GStruct416 message)
	{
		Debug.Log("MsgType.NotReady !!!!!!!!!!!!!!!!!!!!");
	}

	// Token: 0x06009729 RID: 38697 RVA: 0x004C1E50 File Offset: 0x004C0050
	public void method_6(GStruct416 message)
	{
		GClass3071 connection = message.Connection;
		Debug.LogFormat("OnDisconnect: hostId:{0}, connectionId:{1}", new object[]
		{
			connection.HostIndex,
			connection.ConnectionIndex
		});
		this.Interface12_0.OnDisconnect(connection);
	}

	// Token: 0x04007C70 RID: 31856
	[NonSerialized]
	public Class1650.Interface12 Interface12_0;

	// Token: 0x02002BF4 RID: 11252
	public interface Interface12
	{
		// Token: 0x06012F0C RID: 77580
		void OnConnect(GClass3071 connection);

		// Token: 0x06012F0D RID: 77581
		void OnDisconnect(GClass3071 connection);
	}
}
