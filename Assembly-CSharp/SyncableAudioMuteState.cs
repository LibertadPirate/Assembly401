using System;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using UnityEngine;

// Token: 0x0200059A RID: 1434
public class SyncableAudioMuteState : ISyncAble
{
	// Token: 0x06002EBB RID: 11963 RVA: 0x0032E464 File Offset: 0x0032C664
	public void Start()
	{
		if (this._handlersAudioSourceMute == null)
		{
			return;
		}
		foreach (HandlerAudioSourceMute handlerAudioSourceMute in this._handlersAudioSourceMute)
		{
			if (!(handlerAudioSourceMute == null))
			{
				handlerAudioSourceMute.OnMuteStateChanged += this.method_2;
			}
		}
	}

	// Token: 0x06002EBC RID: 11964 RVA: 0x00195B76 File Offset: 0x00193D76
	public override void Serialize(GInterface131 writerStream)
	{
		writerStream.Write(this.nullable_0 != null);
		if (this.nullable_0 == null)
		{
			return;
		}
		writerStream.Write(this.nullable_0.Value);
	}

	// Token: 0x06002EBD RID: 11965 RVA: 0x0032E4B0 File Offset: 0x0032C6B0
	public override void Deserialize(IDataReader readerStream)
	{
		if (!readerStream.ReadBool())
		{
			return;
		}
		this.nullable_0 = new bool?(readerStream.ReadBool());
		try
		{
			this.method_1();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	// Token: 0x06002EBE RID: 11966 RVA: 0x0032E4F8 File Offset: 0x0032C6F8
	public void method_1()
	{
		if (this._handlersAudioSourceMute == null)
		{
			return;
		}
		if (this.nullable_0 == null)
		{
			return;
		}
		HandlerAudioSourceMute[] handlersAudioSourceMute = this._handlersAudioSourceMute;
		for (int i = 0; i < handlersAudioSourceMute.Length; i++)
		{
			handlersAudioSourceMute[i].ApplyState(this.nullable_0.Value);
		}
	}

	// Token: 0x06002EC0 RID: 11968 RVA: 0x00195BB0 File Offset: 0x00193DB0
	[CompilerGenerated]
	public void method_2(bool nextState)
	{
		this.nullable_0 = new bool?(nextState);
	}

	// Token: 0x040024F1 RID: 9457
	[SerializeField]
	private HandlerAudioSourceMute[] _handlersAudioSourceMute;

	// Token: 0x040024F2 RID: 9458
	private bool? nullable_0;
}
