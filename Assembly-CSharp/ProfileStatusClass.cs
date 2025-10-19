using System;
using System.Collections.Generic;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001185 RID: 4485
public class ProfileStatusClass
{
	// Token: 0x06008D9D RID: 36253 RVA: 0x004A2E10 File Offset: 0x004A1010
	public bool IsAppropriateStatusChange(EProfileStatus newValue)
	{
		HashSet<EProfileStatus> hashSet;
		return !ProfileStatusClass.Dictionary_0.TryGetValue(this.status, out hashSet) || !hashSet.Contains(newValue);
	}

	// Token: 0x06008D9E RID: 36254 RVA: 0x004A2E40 File Offset: 0x004A1040
	public override string ToString()
	{
		return string.Format("Profileid: {0}, Status: {1}, RaidMode: {2}, Ip: {3}, Port: {4}, Location: {5}, Sid: {6}, GameMode: {7}, shortId: {8}", new object[]
		{
			this.profileid,
			this.status,
			this.raidMode,
			this.ip,
			this.port,
			this.location,
			this.sid,
			this.gameMode,
			this.shortId
		});
	}

	// Token: 0x0400752F RID: 29999
	[NonSerialized]
	public static Dictionary<EProfileStatus, HashSet<EProfileStatus>> Dictionary_0 = new Dictionary<EProfileStatus, HashSet<EProfileStatus>>
	{
		{
			EProfileStatus.Busy,
			new HashSet<EProfileStatus>
			{
				EProfileStatus.MatchWait
			}
		},
		{
			EProfileStatus.Leaving,
			new HashSet<EProfileStatus>
			{
				EProfileStatus.Busy,
				EProfileStatus.MatchWait
			}
		}
	};

	// Token: 0x04007530 RID: 30000
	[JsonProperty("profileid")]
	public string profileid;

	// Token: 0x04007531 RID: 30001
	[JsonProperty("profileToken")]
	public string profileToken;

	// Token: 0x04007532 RID: 30002
	[JsonProperty("status")]
	public EProfileStatus status;

	// Token: 0x04007533 RID: 30003
	[JsonProperty("raidMode")]
	public ERaidMode raidMode;

	// Token: 0x04007534 RID: 30004
	[JsonProperty("ip")]
	public string ip;

	// Token: 0x04007535 RID: 30005
	[JsonProperty("port")]
	public int port;

	// Token: 0x04007536 RID: 30006
	[JsonProperty("location")]
	public string location;

	// Token: 0x04007537 RID: 30007
	[JsonProperty("sid")]
	public string sid;

	// Token: 0x04007538 RID: 30008
	[JsonProperty("mode")]
	public string gameMode;

	// Token: 0x04007539 RID: 30009
	[JsonProperty("shortId")]
	public string shortId;
}
