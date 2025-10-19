using System;

// Token: 0x020004C5 RID: 1221
[Serializable]
public class BotGlobalsCoverSettings
{
	// Token: 0x0600290F RID: 10511 RVA: 0x0031A000 File Offset: 0x00318200
	public BotGlobalsCoverSettings()
	{
		this.Update();
	}

	// Token: 0x06002910 RID: 10512 RVA: 0x0031A234 File Offset: 0x00318434
	public void Update()
	{
		this.SDIST_MAX_REWORK_NOT_TO_SHOOT = this.DIST_MAX_REWORK_NOT_TO_SHOOT * this.DIST_MAX_REWORK_NOT_TO_SHOOT;
		this.MIN_TO_ENEMY_TO_BE_NOT_SAFE_SQRT = this.MIN_TO_ENEMY_TO_BE_NOT_SAFE * this.MIN_TO_ENEMY_TO_BE_NOT_SAFE;
		this.STAY_IF_FAR_SQRT = this.STAY_IF_FAR * this.STAY_IF_FAR;
		this.RUN_IF_FAR_SQRT = this.RUN_IF_FAR * this.RUN_IF_FAR;
		this.DIST_CANT_CHANGE_WAY_SQR = this.DIST_CANT_CHANGE_WAY * this.DIST_CANT_CHANGE_WAY;
		this.MAX_DIST_OF_COVER_SQR = this.MAX_DIST_OF_COVER * this.MAX_DIST_OF_COVER;
	}

	// Token: 0x04001EDC RID: 7900
	[GAttribute4("min Время после которогобог убежавший в засаду может вернутся в режим атаки")]
	public float RETURN_TO_ATTACK_AFTER_AMBUSH_MIN = 20f;

	// Token: 0x04001EDD RID: 7901
	[GAttribute4("max")]
	public float RETURN_TO_ATTACK_AFTER_AMBUSH_MAX = 50f;

	// Token: 0x04001EDE RID: 7902
	[GAttribute4("Дистанция на которой бот пугается выстрела и перестает считать свое укрытие надежным")]
	public float SOUND_TO_GET_SPOTTED = 10f;

	// Token: 0x04001EDF RID: 7903
	[GAttribute4("Время которое после послейдней перестрелки бот будет сидеть в укрытии (При атакующем состоянии) по любому")]
	public float TIME_TO_MOVE_TO_COVER = 15f;

	// Token: 0x04001EE0 RID: 7904
	[GAttribute4("Максимальная дистанция при которйо бот считается в укрытии, после перепоиска точки укрытия")]
	public float MAX_DIST_OF_COVER = 4f;

	// Token: 0x04001EE1 RID: 7905
	[GAttribute4("Дельта для перерасчета поиска укрытия во время бега.")]
	public float CHANGE_RUN_TO_COVER_SEC = 5f;

	// Token: 0x04001EE2 RID: 7906
	[GAttribute4("Дельта для перерасчета поиска укрытия во время бега от гранаты.")]
	public float CHANGE_RUN_TO_COVER_SEC_GREANDE = 0.6f;

	// Token: 0x04001EE3 RID: 7907
	[GAttribute4("")]
	public float MIN_DIST_TO_ENEMY = 9f;

	// Token: 0x04001EE4 RID: 7908
	[GAttribute4("Если мы уже приблизились к нашей точке на Х м. То она не может быть сменена")]
	public float DIST_CANT_CHANGE_WAY = 5f;

	// Token: 0x04001EE5 RID: 7909
	[GAttribute4("Если игрок смотрит на меня и ближе чем Х то укрытия считается ненадежным и будет покинуто")]
	public float DIST_CHECK_SFETY = 20f;

	// Token: 0x04001EE6 RID: 7910
	[GAttribute4("Как часто крытие проверяется на сохранность")]
	public float TIME_CHECK_SAFE = 2f;

	// Token: 0x04001EE7 RID: 7911
	[GAttribute4("Время за которое бот выглядывает и прячется за укрытиям")]
	public float HIDE_TO_COVER_TIME = 1.5f;

	// Token: 0x04001EE8 RID: 7912
	[GAttribute4("")]
	public float MAX_DIST_OF_COVER_SQR;

	// Token: 0x04001EE9 RID: 7913
	[GAttribute4("")]
	public float DIST_CANT_CHANGE_WAY_SQR;

	// Token: 0x04001EEA RID: 7914
	[GAttribute4("Если бот был обнаружет то все точки укрытий в этом радиусе будут помеченны как обнаруженные")]
	public float SPOTTED_COVERS_RADIUS = 5f;

	// Token: 0x04001EEB RID: 7915
	[GAttribute4("Если последний увиденный враг был меньше стольки секунд назад, то бот не в укрытии позиции будет смотреть на последнюю узвестную точку")]
	public float LOOK_LAST_ENEMY_POS_MOVING = 3f;

	// Token: 0x04001EEC RID: 7916
	[GAttribute4("Если последний увиденный враг был меньше стольки секунд назад, и LOOK_LAST_ENEMY_POS_DIST то бот смотр на него ")]
	public float LOOK_LAST_ENEMY_POS_LONG = 10f;

	// Token: 0x04001EED RID: 7917
	[GAttribute4("Если последний увиденный враг был меньше стольки секунд назад, то бот не в укрытии позиции будет смотреть на последнюю узвестную точку")]
	public float LOOK_LAST_ENEMY_POS_DIST = 17f;

	// Token: 0x04001EEE RID: 7918
	[GAttribute4("Если последний увиденный враг был меньше больше X секунд назад, и по боту попали недавно то бот взглянет в сторону урона")]
	public float LOOK_TO_HIT_POINT_IF_LAST_ENEMY = 2f;

	// Token: 0x04001EEF RID: 7919
	[GAttribute4("Время если последняя увиденная точка была меньше стольки сек. Юот при осмотре места подозрительного места.")]
	public float LOOK_LAST_ENEMY_POS_LOOKAROUND = 45f;

	// Token: 0x04001EF0 RID: 7920
	[GAttribute4("Максимальный угл отклонения когда бот сидит в укрытии и смотри вдоль стены")]
	public int OFFSET_LOOK_ALONG_WALL_ANG = 20;

	// Token: 0x04001EF1 RID: 7921
	[GAttribute4("При замечании гранаты все укрытия в этом радиусе будут помеченны как ненадежные.")]
	public float SPOTTED_GRENADE_RADIUS = 23f;

	// Token: 0x04001EF2 RID: 7922
	[GAttribute4("Столько сек укрытия будет оставаться ненадежным.")]
	public float MAX_SPOTTED_TIME_SEC = 45f;

	// Token: 0x04001EF3 RID: 7923
	[GAttribute4("Столько бот сидит в укрытиях передвигаясь перебежками ко врагу который потерялся из виду")]
	public float WAIT_INT_COVER_FINDING_ENEMY = 2f;

	// Token: 0x04001EF4 RID: 7924
	[GAttribute4("")]
	public float CLOSE_DIST_POINT_SQRT = 4f;

	// Token: 0x04001EF5 RID: 7925
	[GAttribute4("Через сколько секунд для выглядывания из за угрытия позция точно будет считаться непростреливаемой.")]
	public float DELTA_SEEN_FROM_COVE_LAST_POS = 15f;

	// Token: 0x04001EF6 RID: 7926
	[GAttribute4("При")]
	public bool MOVE_TO_COVER_WHEN_TARGET;

	// Token: 0x04001EF7 RID: 7927
	[GAttribute4("")]
	public bool RUN_COVER_IF_CAN_AND_NO_ENEMIES;

	// Token: 0x04001EF8 RID: 7928
	[GAttribute4("Столько укрытие будет ненадежным после броска гранаты рядом.")]
	public float SPOTTED_GRENADE_TIME = 7f;

	// Token: 0x04001EF9 RID: 7929
	[GAttribute4("При поске точек на максимальную близость к бот будет учитываться дельта по У")]
	public bool DEPENDS_Y_DIST_TO_BOT;

	// Token: 0x04001EFA RID: 7930
	[GAttribute4("Бот будет убегать в укрытие если оно ближе чем Х")]
	public float RUN_IF_FAR = 15f;

	// Token: 0x04001EFB RID: 7931
	[GAttribute4("")]
	public float RUN_IF_FAR_SQRT;

	// Token: 0x04001EFC RID: 7932
	[GAttribute4("Бот будет идти отстреливаясь в укрытие если оно ближе чем Х но больше чем RUN_IF_FAR")]
	public float STAY_IF_FAR = 25f;

	// Token: 0x04001EFD RID: 7933
	[GAttribute4("")]
	public float STAY_IF_FAR_SQRT;

	// Token: 0x04001EFE RID: 7934
	[GAttribute4("проверять безопастность укрытия по тому смотрит ли на него враг.")]
	public bool CHECK_COVER_ENEMY_LOOK;

	// Token: 0x04001EFF RID: 7935
	[GAttribute4("Если рядом с ботом который сидит в укрытии сделанно больше чем Х выстрелов то он посчитает это укрытие невалидным")]
	public int SHOOT_NEAR_TO_LEAVE = 3;

	// Token: 0x04001F00 RID: 7936
	[GAttribute4("Если рядом с ботом который сидит в укрытии был сделан выстрел то он будет считать не чаще чем раз в Х сек")]
	public float SHOOT_NEAR_SEC_PERIOD = 1f;

	// Token: 0x04001F01 RID: 7937
	[GAttribute4("Если вражины в бот попали больше чем Х то он посчитает укрытие невалидным")]
	public int HITS_TO_LEAVE_COVER = 2;

	// Token: 0x04001F02 RID: 7938
	[GAttribute4("Если не вражины в бота попали больше чем Х то он посчитает укрытие невалидным")]
	public int HITS_TO_LEAVE_COVER_UNKNOWN = 2;

	// Token: 0x04001F03 RID: 7939
	[GAttribute4("Столько времени посл того как бота выкинут из укрытия он будет в догфайте")]
	public float DOG_FIGHT_AFTER_LEAVE = 4f;

	// Token: 0x04001F04 RID: 7940
	[GAttribute4("Игноировать стены при сидении в укртии при реакции на выстрелы.")]
	public bool NOT_LOOK_AT_WALL_IS_DANGER = true;

	// Token: 0x04001F05 RID: 7941
	[GAttribute4("Если указано число больше чем 0 то бот будет стараться выбирать укрытия с уровнем защиты более Х")]
	public float MIN_DEFENCE_LEVEL;

	// Token: 0x04001F06 RID: 7942
	[GAttribute4("Если в результате поика в ближайшем радиусе укрытий откуда можно стрелять нет то след итерация будет без обязательной стрельбы")]
	public bool REWORK_NOT_TO_SHOOT = true;

	// Token: 0x04001F07 RID: 7943
	[GAttribute4("Удалять ли точки ЗА точками угрозы")]
	public bool DELETE_POINTS_BEHIND_ENEMIES = true;

	// Token: 0x04001F08 RID: 7944
	[GAttribute4("Если блиэе к точке чем GOOD_DIST_TO_POINT*Х - то точка хорошая")]
	public float GOOD_DIST_TO_POINT_COEF = 1.8f;

	// Token: 0x04001F09 RID: 7945
	[GAttribute4("Если враг подошел ближе чем Х и враг был виден то бот покинет укрытие")]
	public float ENEMY_DIST_TO_GO_OUT = 1f;

	// Token: 0x04001F0A RID: 7946
	[GAttribute4("Проверка при поиске укрытий на наличие рядом ближайшего друга")]
	public bool CHECK_CLOSEST_FRIEND;

	// Token: 0x04001F0B RID: 7947
	[GAttribute4("")]
	public float MIN_TO_ENEMY_TO_BE_NOT_SAFE_SQRT;

	// Token: 0x04001F0C RID: 7948
	[GAttribute4("Если враг ближе чем Х к этой точке то бот будет считать что там нельзя спрятаться")]
	public float MIN_TO_ENEMY_TO_BE_NOT_SAFE = 8f;

	// Token: 0x04001F0D RID: 7949
	[GAttribute4("Если нельзя выглядывать, то надо ли сидеть")]
	public bool SIT_DOWN_WHEN_HOLDING;

	// Token: 0x04001F0E RID: 7950
	[GAttribute4("Если врага не видно больше чем Х сек , то бот покинет стационарку")]
	public float STATIONARY_WEAPON_NO_ENEMY_GETUP = 6f;

	// Token: 0x04001F0F RID: 7951
	[GAttribute4("Если стационарка дальше чем Х то бот точно не будет сипользовать эту стационарку")]
	public float STATIONARY_WEAPON_MAX_DIST_TO_USE = 50f;

	// Token: 0x04001F10 RID: 7952
	[GAttribute4("Сколько раз бот должен почуствовать пулю что бы покинуть стационарку")]
	public int STATIONARY_SPOTTED_TIMES_TO_LEAVE = 3;

	// Token: 0x04001F11 RID: 7953
	[GAttribute4("Глобальный переключатель возможности использования стационарки")]
	public bool STATIONARY_CAN_USE = true;

	// Token: 0x04001F12 RID: 7954
	[GAttribute4("Может ли бот находять в хорошем укрытии решить перейти на стационарку")]
	public bool CAN_END_SHOOT_FROM_COVER_CAUSE_STATIONARY = true;

	// Token: 0x04001F13 RID: 7955
	[GAttribute4("Дельта проверки желания пойти к стационарки")]
	public float CAN_END_SHOOT_FROM_COVER_CAUSE_STATIONARY_DELTA = 5f;

	// Token: 0x04001F14 RID: 7956
	[GAttribute4("Радиус проверки желания пойти к стационарки")]
	public float CAN_END_SHOOT_FROM_COVER_CAUSE_STATIONARY_RADIUS = 30f;

	// Token: 0x04001F15 RID: 7957
	[GAttribute4("Если врга виден (не мы подвластен обстрелу) и ближе чем Х метров то кончаем холдить. ")]
	public float END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE = 15f;

	// Token: 0x04001F16 RID: 7958
	[GAttribute4("Если враг дальше чем X то  прекращать поиск укрытий откуда можно стрелять")]
	public float DIST_MAX_REWORK_NOT_TO_SHOOT = 50f;

	// Token: 0x04001F17 RID: 7959
	[GAttribute4("Если враг дальше чем X то  прекращать поиск укрытий откуда можно стрелять")]
	public float SDIST_MAX_REWORK_NOT_TO_SHOOT = 7225f;

	// Token: 0x04001F18 RID: 7960
	[GAttribute4("Использовать опасные зоны и замечать их")]
	public bool USE_DANGER_AREAS = true;

	// Token: 0x04001F19 RID: 7961
	[GAttribute4("")]
	public int MAX_ITERATIONS = 50;

	// Token: 0x04001F1A RID: 7962
	[GAttribute4("Через сколько секунд бот покинет укрытия если цель видна а стрелять не может.")]
	public float CHANGE_COVER_IF_CANT_SHOOT_SEC = 8f;

	// Token: 0x04001F1B RID: 7963
	[GAttribute4("")]
	public bool SHALL_CHANGE_COVER_IF_CAN_SHOOT;

	// Token: 0x04001F1C RID: 7964
	[GAttribute4("дистанция до ближайшего друга что бы укрытие считалось не оч хорошим.")]
	public float CHECK_CLOSEST_FRIEND_DIST = 12f;

	// Token: 0x04001F1D RID: 7965
	[GAttribute4("дистанция до врага когда нельзя вертеться если лежишь в холд позишен")]
	public float CAN_LAY_TO_COVER_DIST_LOOK_TO_ENEMY = -1f;

	// Token: 0x04001F1E RID: 7966
	[GAttribute4("Может ли ложиться в укрытия если оно лежачего типа")]
	public bool CAN_LAY_TO_COVER;
}
