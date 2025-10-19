using System;

// Token: 0x020004CA RID: 1226
[Serializable]
public class BotGlobalsBossSettings
{
	// Token: 0x06002919 RID: 10521 RVA: 0x0031ABC8 File Offset: 0x00318DC8
	public BotGlobalsBossSettings()
	{
		this.Update();
	}

	// Token: 0x0600291A RID: 10522 RVA: 0x0031B0A4 File Offset: 0x003192A4
	public void Update()
	{
		this.KOJANIY_DIST_CORE_SPOS_RECALC_SQRT = this.KOJANIY_DIST_CORE_SPOS_RECALC * this.KOJANIY_DIST_CORE_SPOS_RECALC;
		this.BOSS_DIST_TO_WARNING_OUT_SQRT = this.BOSS_DIST_TO_WARNING_OUT * this.BOSS_DIST_TO_WARNING_OUT;
		this.BOSS_DIST_TO_WARNING_OUT_SQRT_ALLY = this.BOSS_DIST_TO_WARNING_OUT_ALLY * this.BOSS_DIST_TO_WARNING_OUT_ALLY;
		this.BOSS_DIST_TO_SHOOT_SQRT = this.BOSS_DIST_TO_SHOOT * this.BOSS_DIST_TO_SHOOT;
		this.BOSS_DIST_TO_SHOOT_SQRT_ALLY = this.BOSS_DIST_TO_SHOOT_ALLY * this.BOSS_DIST_TO_SHOOT_ALLY;
		this.BOSS_DIST_TO_WARNING_SQRT = this.BOSS_DIST_TO_WARNING * this.BOSS_DIST_TO_WARNING;
		this.BOSS_DIST_TO_WARNING_SQRT_ALLY = this.BOSS_DIST_TO_WARNING_ALLY * this.BOSS_DIST_TO_WARNING_ALLY;
		this.BOSS_DIST_TO_WARNING_SQRT_USEC = this.BOSS_DIST_TO_WARNING_USEC * this.BOSS_DIST_TO_WARNING_USEC;
		this.BOSS_DIST_TO_WARNING_SQRT_USEC_ALLY = this.BOSS_DIST_TO_WARNING_USEC_ALLY * this.BOSS_DIST_TO_WARNING_USEC_ALLY;
		this.BOSS_DIST_TO_WARNING_SQRT_BEAR = this.BOSS_DIST_TO_WARNING_BEAR * this.BOSS_DIST_TO_WARNING_BEAR;
		this.BOSS_DIST_TO_WARNING_SQRT_BEAR_ALLY = this.BOSS_DIST_TO_WARNING_BEAR_ALLY * this.BOSS_DIST_TO_WARNING_BEAR_ALLY;
		this.MAX_DIST_DECIDER_TO_SEND_SQRT = this.MAX_DIST_DECIDER_TO_SEND * this.MAX_DIST_DECIDER_TO_SEND;
		this.MAX_DIST_COVER_BOSS_SQRT = this.MAX_DIST_COVER_BOSS * this.MAX_DIST_COVER_BOSS;
		this.KOJANIY_MIN_DIST_TO_LOOT_SQRT = this.KOJANIY_MIN_DIST_TO_LOOT * this.KOJANIY_MIN_DIST_TO_LOOT;
	}

	// Token: 0x04002013 RID: 8211
	[GAttribute4("Дистанция ближе которой босс будет предупреждать")]
	public float BOSS_DIST_TO_WARNING = 34f;

	// Token: 0x04002014 RID: 8212
	[GAttribute4("Дистанция ближе которой босс будет предупреждать. Только для друзей отряда")]
	public float BOSS_DIST_TO_WARNING_ALLY = 3f;

	// Token: 0x04002015 RID: 8213
	[GAttribute4("")]
	public float BOSS_DIST_TO_WARNING_SQRT = 576f;

	// Token: 0x04002016 RID: 8214
	[GAttribute4("")]
	public float BOSS_DIST_TO_WARNING_SQRT_ALLY = 9f;

	// Token: 0x04002017 RID: 8215
	[GAttribute4("Дистанция ближе которой босс будет предупреждать игроков фракции юсек")]
	public float BOSS_DIST_TO_WARNING_USEC = 34f;

	// Token: 0x04002018 RID: 8216
	[GAttribute4("Дистанция ближе которой босс будет предупреждать игроков фракции юсек. Только для друзей отряда")]
	public float BOSS_DIST_TO_WARNING_USEC_ALLY = 3f;

	// Token: 0x04002019 RID: 8217
	[GAttribute4("")]
	public float BOSS_DIST_TO_WARNING_SQRT_USEC = 576f;

	// Token: 0x0400201A RID: 8218
	[GAttribute4("")]
	public float BOSS_DIST_TO_WARNING_SQRT_USEC_ALLY = 9f;

	// Token: 0x0400201B RID: 8219
	[GAttribute4("Дистанция ближе которой босс будет предупреждать игроков фракции bear")]
	public float BOSS_DIST_TO_WARNING_BEAR = 34f;

	// Token: 0x0400201C RID: 8220
	[GAttribute4("Дистанция ближе которой босс будет предупреждать игроков фракции bear. Только для друзей отряда")]
	public float BOSS_DIST_TO_WARNING_BEAR_ALLY = 3f;

	// Token: 0x0400201D RID: 8221
	[GAttribute4("")]
	public float BOSS_DIST_TO_WARNING_SQRT_BEAR = 576f;

	// Token: 0x0400201E RID: 8222
	[GAttribute4("")]
	public float BOSS_DIST_TO_WARNING_SQRT_BEAR_ALLY = 9f;

	// Token: 0x0400201F RID: 8223
	[GAttribute4("Дистанция выйдя за которую босс перестает обращать внимание на дикого")]
	public float BOSS_DIST_TO_WARNING_OUT = 43f;

	// Token: 0x04002020 RID: 8224
	[GAttribute4("Дистанция выйдя за которую босс перестает обращать внимание на дикого. Только для друзей отряда")]
	public float BOSS_DIST_TO_WARNING_OUT_ALLY = 5f;

	// Token: 0x04002021 RID: 8225
	[GAttribute4("")]
	public float BOSS_DIST_TO_WARNING_OUT_SQRT = 1089f;

	// Token: 0x04002022 RID: 8226
	[GAttribute4("")]
	public float BOSS_DIST_TO_WARNING_OUT_SQRT_ALLY = 529f;

	// Token: 0x04002023 RID: 8227
	[GAttribute4("Дистанция ближе которой босс будет стрелять.")]
	public float BOSS_DIST_TO_SHOOT = 16f;

	// Token: 0x04002024 RID: 8228
	[GAttribute4("Дистанция ближе которой босс будет стрелять. Только для друзей отряда")]
	public float BOSS_DIST_TO_SHOOT_ALLY = 1f;

	// Token: 0x04002025 RID: 8229
	[GAttribute4("")]
	public float BOSS_DIST_TO_SHOOT_SQRT = 9f;

	// Token: 0x04002026 RID: 8230
	[GAttribute4("")]
	public float BOSS_DIST_TO_SHOOT_SQRT_ALLY = 1f;

	// Token: 0x04002027 RID: 8231
	[GAttribute4("")]
	public float CHANCE_TO_SEND_GRENADE_100 = 100f;

	// Token: 0x04002028 RID: 8232
	[GAttribute4("Дистанция до босса, если до от потенциального укрытия больше чем Х то боты будут не будут занимать его.")]
	public float MAX_DIST_COVER_BOSS = 25f;

	// Token: 0x04002029 RID: 8233
	[GAttribute4("")]
	public float MAX_DIST_COVER_BOSS_SQRT;

	// Token: 0x0400202A RID: 8234
	[GAttribute4("Дистанция если враг ближе Х то будет отправленна проверка или запрошен бросок грены")]
	public float MAX_DIST_DECIDER_TO_SEND = 35f;

	// Token: 0x0400202B RID: 8235
	[GAttribute4("")]
	public float MAX_DIST_DECIDER_TO_SEND_SQRT;

	// Token: 0x0400202C RID: 8236
	[GAttribute4("Через столько после потери из видения босс решала будет отправлять челов на проверку")]
	public float TIME_AFTER_LOSE = 15f;

	// Token: 0x0400202D RID: 8237
	[GAttribute4("Но не больше чем Х")]
	public float TIME_AFTER_LOSE_DELTA = 60f;

	// Token: 0x0400202E RID: 8238
	[GAttribute4("Столько он попробудет отправить")]
	public int PERSONS_SEND = 2;

	// Token: 0x0400202F RID: 8239
	[GAttribute4("Через столько он попробует отправить еще раз")]
	public float DELTA_SEARCH_TIME = 18f;

	// Token: 0x04002030 RID: 8240
	[GAttribute4("Является ли нахождение всех в укрытиях необходимым условием что бы отправлять на проверку")]
	public bool COVER_TO_SEND = true;

	// Token: 0x04002031 RID: 8241
	[GAttribute4("Столько босс не будет стрелять во врага дикого пока с ним разбирается свита если этот дикий не стреляет в самого босса")]
	public float WAIT_NO_ATTACK_SAVAGE = 10f;

	// Token: 0x04002032 RID: 8242
	[GAttribute4("Шанс что при выборе пути для патрулирования босс выберет Маршрут Отдыха а не основной")]
	public float CHANCE_USE_RESERVE_PATROL_100 = 50f;

	// Token: 0x04002033 RID: 8243
	[GAttribute4("время, через которое предупреждение будет считаться завершённым")]
	public float WARN_PLAYER_PERIOD = 15f;

	// Token: 0x04002034 RID: 8244
	[GAttribute4("объём регенерации хп в бою за минуту (применяется раз в 3 секунды)")]
	public float EFFECT_REGENERATION_PER_MIN;

	// Token: 0x04002035 RID: 8245
	[GAttribute4("использовать ли обезболивающие на старте")]
	public bool EFFECT_PAINKILLER;

	// Token: 0x04002036 RID: 8246
	[GAttribute4("Игнорировать голод и жажду")]
	public bool DISABLE_METABOLISM = true;

	// Token: 0x04002037 RID: 8247
	[GAttribute4("Дистанция по высоте в рамках которой игрок считается врагом киллы")]
	public float KILLA_Y_DELTA_TO_BE_ENEMY_BOSS = 5f;

	// Token: 0x04002038 RID: 8248
	[GAttribute4("Дистанция в рамках которой игрок считается врагом киллы")]
	public float KILLA_DITANCE_TO_BE_ENEMY_BOSS = 45f;

	// Token: 0x04002039 RID: 8249
	[GAttribute4("Через сколько секунд босс пойдет искать")]
	public float KILLA_START_SEARCH_SEC = 40f;

	// Token: 0x0400203A RID: 8250
	[GAttribute4("Сколько длиться контузия.")]
	public float KILLA_CONTUTION_TIME = 5f;

	// Token: 0x0400203B RID: 8251
	[GAttribute4("ближняя дистанция")]
	public float KILLA_CLOSE_ATTACK_DIST = 8f;

	// Token: 0x0400203C RID: 8252
	[GAttribute4("средняя дистанция")]
	public float KILLA_MIDDLE_ATTACK_DIST = 22f;

	// Token: 0x0400203D RID: 8253
	[GAttribute4("дальняя дистанция")]
	public float KILLA_LARGE_ATTACK_DIST = 41f;

	// Token: 0x0400203E RID: 8254
	[GAttribute4("для остановки и ожидания поиска дистанция")]
	public float KILLA_SEARCH_METERS = 30f;

	// Token: 0x0400203F RID: 8255
	[GAttribute4("Дистанция для поиска укрытий в режиме защиты")]
	public float KILLA_DEF_DIST_SQRT = 225f;

	// Token: 0x04002040 RID: 8256
	[GAttribute4("Если бот в течении этой дельты никого не нашел и побывал ближе чем KILLA_SEARCH_METERS то он пойдет посидит отдохнет.")]
	public float KILLA_SEARCH_SEC_STOP_AFTER_COMING = 25f;

	// Token: 0x04002041 RID: 8257
	[GAttribute4("Если место с которого надо сапресить дальше чем Х то он не будет сапресить.")]
	public float KILLA_DIST_TO_GO_TO_SUPPRESS = 6f;

	// Token: 0x04002042 RID: 8258
	[GAttribute4("Сколько ждать и не бежать после подавления гранатой")]
	public float KILLA_AFTER_GRENADE_SUPPRESS_DELAY = 2f;

	// Token: 0x04002043 RID: 8259
	[GAttribute4("После скольки штурмов долен настать перерыв")]
	public int KILLA_CLOSEATTACK_TIMES = 3;

	// Token: 0x04002044 RID: 8260
	[GAttribute4("Длительность перерыва")]
	public float KILLA_CLOSEATTACK_DELAY = 10f;

	// Token: 0x04002045 RID: 8261
	[GAttribute4("Килла базовое время ожидания в укрытии.")]
	public float KILLA_HOLD_DELAY = 5f;

	// Token: 0x04002046 RID: 8262
	[GAttribute4("Если перед набегом на врага пуль меньше чем Х то килла перезарядится")]
	public int KILLA_BULLET_TO_RELOAD = 15;

	// Token: 0x04002047 RID: 8263
	[GAttribute4("Если перед набегом на врага пуль меньше чем Х то килла перезарядится")]
	public float PERCENT_BULLET_TO_RELOAD = 0.6f;

	// Token: 0x04002048 RID: 8264
	[GAttribute4("Будет ли босс предупреждать (с учетом дистанции)")]
	public bool SHALL_WARN = true;

	// Token: 0x04002049 RID: 8265
	[GAttribute4("")]
	public int KILLA_ENEMIES_TO_ATTACK = 3;

	// Token: 0x0400204A RID: 8266
	[GAttribute4("Если враги оказываются на короткой дистанции (менее 30м) босс штурмует их.")]
	public float KILLA_ONE_IS_CLOSE = 30f;

	// Token: 0x0400204B RID: 8267
	[GAttribute4("НАсколько дольше килла зажимает от пролетающих мима пуль")]
	public float KILLA_TRIGGER_DOWN_DELAY = 1f;

	// Token: 0x0400204C RID: 8268
	[GAttribute4("НАсколько дольше килла выглядывает из укрытия")]
	public float KILLA_WAIT_IN_COVER_COEF = 1f;

	// Token: 0x0400204D RID: 8269
	[GAttribute4("Дистанция по высоте в рамках которой игрок считается врагом тагиллы")]
	public float TAGILLA_Y_DELTA_TO_BE_ENEMY_BOSS = 2f;

	// Token: 0x0400204E RID: 8270
	[GAttribute4("квадрат дистанции, с которой тагилле на помощь будут приходить дикие.")]
	public float TAGILLA_SAVAGE_HELP_SQR_DIST = 10000f;

	// Token: 0x0400204F RID: 8271
	[GAttribute4("ближняя дистанция с игнорированием безопасности")]
	public float TAGILLA_FORCED_CLOSE_ATTACK_DIST = 7f;

	// Token: 0x04002050 RID: 8272
	[GAttribute4("Если враги оказываются на короткой дистанции (менее 15м) босс штурмует их с бОльшим шансом при срабатывании триггера. Расстояние считается по навмешу!")]
	public float TAGILLA_FIRST_ASSAULT_RADIUS = 15f;

	// Token: 0x04002051 RID: 8273
	[GAttribute4("шанс штурма при успешном срабатывании триггера на меньшем радиусе.")]
	public float TAGILLA_FIRST_ASSAULT_CHANCE = 100f;

	// Token: 0x04002052 RID: 8274
	[GAttribute4("Если враги оказываются на короткой дистанции (менее 30м) босс штурмует их с меньшим шансом при срабатывании триггера. Расстояние считается по навмешу!")]
	public float TAGILLA_SECOND_ASSAULT_RADIUS = 30f;

	// Token: 0x04002053 RID: 8275
	[GAttribute4("шанс штурма при успешном срабатывании триггера на большем радиусе.")]
	public float TAGILLA_SECOND_ASSAULT_CHANCE = 30f;

	// Token: 0x04002054 RID: 8276
	[GAttribute4("квадрат дистанции, начиная с которой Тагилла будет считать врага замеченным, даже если не видел его. В идеале - TAGILLA_CLOSE_ATTACK_DIST")]
	public float TAGILLA_FEEL_ENEMY_DIST_SQR = 900f;

	// Token: 0x04002055 RID: 8277
	[GAttribute4("прекратить преследование, если не нанёс удар в течение такого количества секунд")]
	public float TAGILLA_TIME_TO_PURSUIT_WITHOUT_HITS = 6f;

	// Token: 0x04002056 RID: 8278
	[GAttribute4("не принимать решение преследовать чаще чем раз в X секунд")]
	public float TAGILLA_MELEE_ATTACK_NEXT_DECISION_PERIOD = 10.5f;

	// Token: 0x04002057 RID: 8279
	[GAttribute4("шанс штурма при перезарядке")]
	public float TAGILLA_MELEE_CHANCE_RELOAD = 100f;

	// Token: 0x04002058 RID: 8280
	[GAttribute4("шанс штурма при использовании предмета")]
	public float TAGILLA_MELEE_CHANCE_INTERACTION = 100f;

	// Token: 0x04002059 RID: 8281
	[GAttribute4("шанс штурма при использовании инвентаря")]
	public float TAGILLA_MELEE_CHANCE_INVENTORY = 100f;

	// Token: 0x0400205A RID: 8282
	[GAttribute4("шанс штурма при использовании аптечки")]
	public float TAGILLA_MELEE_CHANCE_MEDS = 100f;

	// Token: 0x0400205B RID: 8283
	[GAttribute4("шанс штурма при близком приближении")]
	public float TAGILLA_MELEE_CHANCE_FORCED = 100f;

	// Token: 0x0400205C RID: 8284
	[GAttribute4("минимальное время между окончанием предыдущего штурма и началом следующего")]
	public float TAGILLA_MIN_TIME_TO_REPEAT_MELEE_ASSAULT = 8f;

	// Token: 0x0400205D RID: 8285
	[GAttribute4("дистанция хотя бы 1 врага до лута меньше чем Х когда все заняли позиции то атаковать")]
	public float KOJANIY_DIST_WHEN_READY = 40f;

	// Token: 0x0400205E RID: 8286
	[GAttribute4("дляу учета количества врагов учитывается этот радиус.")]
	public float KOJANIY_DIST_TO_BE_ENEMY = 200f;

	// Token: 0x0400205F RID: 8287
	[GAttribute4("Дистанция до лута что бы можно было атаковать")]
	public float KOJANIY_MIN_DIST_TO_LOOT = 20f;

	// Token: 0x04002060 RID: 8288
	[GAttribute4("")]
	public float KOJANIY_MIN_DIST_TO_LOOT_SQRT = 100f;

	// Token: 0x04002061 RID: 8289
	[GAttribute4("Если враг подошел ближе чем Х к свите/боссу то атаковать.")]
	public float KOJANIY_DIST_ENEMY_TOO_CLOSE = 15f;

	// Token: 0x04002062 RID: 8290
	[GAttribute4("Коэфициент допуска к луту по дистанции для врагов больше 1")]
	public float KOJANIY_MANY_ENEMIES_COEF = 1.5f;

	// Token: 0x04002063 RID: 8291
	[GAttribute4("Стартовая позиция при драки - true- отсчитывается от бота. false- отсчитывается от Позции для окружения игрока")]
	public bool KOJANIY_FIGHT_CENTER_POS_ME;

	// Token: 0x04002064 RID: 8292
	[GAttribute4("Дистанция для пересчета. Если последняя точка пересчета больше чем Х относительно новой.")]
	public float KOJANIY_DIST_CORE_SPOS_RECALC = 25f;

	// Token: 0x04002065 RID: 8293
	[GAttribute4("")]
	public float KOJANIY_DIST_CORE_SPOS_RECALC_SQRT;

	// Token: 0x04002066 RID: 8294
	[GAttribute4("Через сколько кожаный или один из помошников после потери цели из виду дадут выстрелов")]
	public float KOJANIY_START_SUPPERS_SHOOTS_SEC = 30f;

	// Token: 0x04002067 RID: 8295
	[GAttribute4("Через сколько после первого ложного обстрела можно будет начать второй")]
	public float KOJANIY_START_NEXT_SUPPERS_SHOOTS_SEC = 90f;

	// Token: 0x04002068 RID: 8296
	[GAttribute4("если врагов строго больше чем Х то будет использованна защитная тактика")]
	public int KOJANIY_SAFE_ENEMIES = 1;

	// Token: 0x04002069 RID: 8297
	[GAttribute4("Через сколько секунд после пропадения из виду боссу/фолловеру становится пох на врага.")]
	public float KOJANIY_TAKE_CARE_ABOULT_ENEMY_DELTA = 2f;

	// Token: 0x0400206A RID: 8298
	[GAttribute4("Через сколько секунд после пропадения из виду боссу/фолловеру пойдут в ближайшее укрытие")]
	public float KOJANIY_WANNA_GO_TO_CLOSEST_COVER = 15f;

	// Token: 0x0400206B RID: 8299
	[GAttribute4("название желаемого типа пути")]
	public string GLUHAR_FOLLOWER_PATH_NAME = "Attack";

	// Token: 0x0400206C RID: 8300
	[GAttribute4("")]
	public float GLUHAR_FOLLOWER_SCOUT_DIST_START_ATTACK = 80f;

	// Token: 0x0400206D RID: 8301
	[GAttribute4("")]
	public float GLUHAR_FOLLOWER_SCOUT_DIST_END_ATTACK = 120f;

	// Token: 0x0400206E RID: 8302
	[GAttribute4("")]
	public float GLUHAR_BOSS_WANNA_ATTACK_CHANCE_0_100 = 150f;

	// Token: 0x0400206F RID: 8303
	[GAttribute4("Дистанция ДО босса с которой можно атаковать ассаутерам.")]
	public float GLUHAR_ASSAULT_ATTACK_DIST = 80f;

	// Token: 0x04002070 RID: 8304
	[GAttribute4("Дистанция если првевысить её то асаутеры перестанут атаковать")]
	public float GLUHAR_STOP_ASSAULT_ATTACK_DIST = 260f;

	// Token: 0x04002071 RID: 8305
	[GAttribute4("")]
	public float GLUHAR_TIME_TO_ASSAULT = 10f;

	// Token: 0x04002072 RID: 8306
	[GAttribute4("Если бот должен охранять босса, но в текщем укрытии дистанция больше чем Х     то он постарается поменять укртие на поближе")]
	public float DIST_TO_PROTECT_BOSS = 15f;

	// Token: 0x04002073 RID: 8307
	[GAttribute4("Через какое время босс проверит и захочет вызвать подкрепу . Если <0 то не работает")]
	public float GLUHAR_SEC_TO_REINFORSMENTS = -1f;

	// Token: 0x04002074 RID: 8308
	[GAttribute4("Может ли глухать вызывать подкрепу по этим ивентам")]
	public bool GLUHAR_REINFORSMENTS_BY_EXIT;

	// Token: 0x04002075 RID: 8309
	[GAttribute4("Может ли глухать вызывать подкрепу по этим ивентам")]
	public bool GLUHAR_REINFORSMENTS_BY_EVENT;

	// Token: 0x04002076 RID: 8310
	[GAttribute4("Может ли глухать вызывать подкрепу по этим ивентам")]
	public bool GLUHAR_REINFORSMENTS_BY_PLAYER_COME_TO_ZONE;

	// Token: 0x04002077 RID: 8311
	[GAttribute4("Если фоловеров меньше чем Х то можно вызывать подкрепу   . Если <0 то не работает")]
	public int GLUHAR_FOLLOWERS_TO_REINFORSMENTS = -1;

	// Token: 0x04002078 RID: 8312
	[GAttribute4("Целевое кол-во по роли")]
	public int GLUHAR_FOLLOWERS_SECURITY = 3;

	// Token: 0x04002079 RID: 8313
	[GAttribute4("Целевое кол-во по роли")]
	public int GLUHAR_FOLLOWERS_ASSAULT = 2;

	// Token: 0x0400207A RID: 8314
	[GAttribute4("Целевое кол-во по роли")]
	public int GLUHAR_FOLLOWERS_SCOUT = 2;

	// Token: 0x0400207B RID: 8315
	[GAttribute4("Целевое кол-во по роли")]
	public int GLUHAR_FOLLOWERS_SNIPE;

	// Token: 0x0400207C RID: 8316
	[GAttribute4("Дистанция до босса когда он начинает хотеть идти убивать если штурмовики дереться")]
	public float GLUHAR_BOSS_DIST_TO_ENEMY_WANT_KILL = 40f;

	// Token: 0x0400207D RID: 8317
	[GAttribute4("Сколько секунд отходить в укрытия если тебя концули и враг не виден   ")]
	public float IF_I_HITTED_GO_AWAY_SEC_HIT = 2f;

	// Token: 0x0400207E RID: 8318
	[GAttribute4("На сколько бот должен отстать от боса что бы перейти на бег если он использует передвижение с остановками.")]
	public float DIST_TO_START_RUN_FOR_COVER_WITH_STOP = 14f;

	// Token: 0x0400207F RID: 8319
	[GAttribute4("На сколько оставшаяся дистанция пути бота должна отличаться от оставшийся дистанции босса что бы он мог перейти на бег если он использует передвижение с остановками.")]
	public float DELTA_DIST_DEST_BOSS_START_RUN_FOR_COVER_WITH_STOP = 8f;

	// Token: 0x04002080 RID: 8320
	[GAttribute4("Использовать только точки со стрельбой")]
	public bool SANITAR_ONLY_FIGHT_COVERS = true;

	// Token: 0x04002081 RID: 8321
	[GAttribute4("Тактика 2 укрытий")]
	public bool SANITAR_TWO_COVER_TACTIC = true;

	// Token: 0x04002082 RID: 8322
	[GAttribute4("Если фоловров меньше чем Х то предупреждать не будут")]
	public int COUNT_FOLLOWERS_TO_WARN = 1;

	// Token: 0x04002083 RID: 8323
	[GAttribute4("Может ли босс при тактике укрытий использовать кусты")]
	public bool RUN_HIDE_CAN_USE_TREE_COVRES;

	// Token: 0x04002084 RID: 8324
	[GAttribute4("Если расстояния меньше Х то будет игнорироваться видимость врага для атаки ножом")]
	public float SECTANT_INDOOR_DIST_NOT_TO_ATTACK = 6f;

	// Token: 0x04002085 RID: 8325
	[GAttribute4("При добавлении бота во враги из-за пересечения радиуса босса, даёт читерную видимость на кадр")]
	public bool SET_CHEAT_VISIBLE_WHEN_ADD_TO_ENEMY;

	// Token: 0x04002086 RID: 8326
	[GAttribute4("Сколько надо прстоять в круге что бы стать врагом")]
	public float TOTAL_TIME_KILL = 50f;

	// Token: 0x04002087 RID: 8327
	[GAttribute4("Через столько после предупрежедния станет врагом     ")]
	public float TOTAL_TIME_KILL_AFTER_WARN = 5f;

	// Token: 0x04002088 RID: 8328
	[GAttribute4("После скольки пересечений границы круга чел будет атакован")]
	public int COME_INSIDE_TIMES = 5;

	// Token: 0x04002089 RID: 8329
	[GAttribute4("Насколько метров надо отойти от начала предупреждания ботов что бы он прекратил предупреждать")]
	public float BOSS_DIST_TO_WARNING_OUT_DELTA = 15f;

	// Token: 0x0400208A RID: 8330
	[GAttribute4("Насколько метров надо отойти от начала предупреждания ботов что бы он прекратил предупреждать. Только для друзей")]
	public float BOSS_DIST_TO_WARNING_OUT_DELTA_ALLY = 2f;

	// Token: 0x0400208B RID: 8331
	[GAttribute4("ЧЕрез сколько сек после первого дейтсивя педупреждения будет становится враго")]
	public float TOTAL_TIME_KILL_AFTER_START_WARN = 15f;

	// Token: 0x0400208C RID: 8332
	[GAttribute4("Сколько врагов видно что бы попытатья поливать гранатометом")]
	public int BIG_PIPE_ARTILLERY_COUNT = 1;

	// Token: 0x0400208D RID: 8333
	[GAttribute4("Шанс что босс вместо перемещения лежа будет телепортироваться")]
	public float BOSS_ZRYACHIY_TELEPORT_CHANCE = 25f;

	// Token: 0x0400208E RID: 8334
	[GAttribute4("минимальная дистанция до фрага что бы можно было телепортироватся")]
	public float BOSS_ZRYACHIY_MIN_DIST_TO_TELEPORT = 150f;

	// Token: 0x0400208F RID: 8335
	[GAttribute4("сколько секунд проходит с рождения бота что бы можно было телепортироватся")]
	public float BOSS_ZRYACHIY_TELEPORT_CAN_SECONDS_FROM_START = 99999f;

	// Token: 0x04002090 RID: 8336
	[GAttribute4("минимальная дистанция для выбора следущего укрытия")]
	public float BOSS_ZRYACHIY_MIN_DIST_TO_NEXT_COVER = 3f;

	// Token: 0x04002091 RID: 8337
	[GAttribute4("минимальный уровень тумана что бы можно было перепортиться")]
	public float BOSS_ZRYACHIY_POSSIBLE_FOG = 0.025f;

	// Token: 0x04002092 RID: 8338
	[GAttribute4("если стоит в тру то не будет добавлять во врагов при убийстве других ботов")]
	public bool NOT_ADD_TO_ENEMY_ON_KILLS;

	// Token: 0x04002093 RID: 8339
	[GAttribute4("Босс может отправлять реквесты самому себе и исполнять их. На случай, если боссу нужна логика из реквестов")]
	public bool ALLOW_REQUEST_SELF = true;

	// Token: 0x04002094 RID: 8340
	[GAttribute4("Если враг стрелял более чем Х сек давно то тагилла может атаковать в мили")]
	public float TAGILLA_MELEE_ATTACK_IF_NO_SHOOT = -1f;
}
