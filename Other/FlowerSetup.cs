using Blender.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace FlowerBoss
{
    public class FlowerSetup
    {
        private readonly string bundlePath = "FlowerBoss:flowerassetbundle";
        public void Init()
        {
            Plugin.Log("Loading Flower Boss");
            AssetHelper.AddPersistentPath(AssetHelper.LoaderType.Multiple, bundlePath);
            On.Level.Awake += Level_Awake;
            On.MausoleumLevel.main_pattern_cr += IEnumerator (On.MausoleumLevel.orig_main_pattern_cr orig, MausoleumLevel self) => { return null; };
            On.TrainLevelBlindSpecterEyeProjectile.x_cr += x_cr;
            On.Level.PlayAnnouncerReady += PlayAnnouncerReady;
            On.ClownLevelClown.intro_cr += intro_cr;
            On.ClownLevelClown.StartBumperCar += StartBumperCar;
            On.ClownLevelClown.bumper_car_cr += bumper_car_cr;
            On.LevelProperties.Mausoleum.CreateTimeline += CreateTimeline;
            //On.Map.Awake += Setpos;
        }

        public Level.Timeline CreateTimeline(On.LevelProperties.Mausoleum.orig_CreateTimeline orig,  LevelProperties.Mausoleum self, Level.Mode mode)
        {
            Level.Timeline timeline = new Level.Timeline();
            switch (mode)
            {
                default:
                    timeline.health = 1400f;
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.93f));
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.79f));
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.5f));
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.32f));
                    break;
                case Level.Mode.Normal:
                    timeline.health = 1400f;
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.93f));
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.79f));
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.5f));
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.32f));
                    break;
                case Level.Mode.Hard:
                    timeline.health = 1400f;
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.93f));
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.79f));
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.5f));
                    timeline.events.Add(new Level.Timeline.Event("WaveTwo", 0.32f));
                    break;
            }
            return timeline;
        }
        private void Setpos(On.Map.orig_Awake orig, Map self)
        {
            orig(self);
            GameObject.Find("PlayerOne").transform.position = new Vector3(-18.2147f, 3.1886f, 3.1886f);
        }

        private IEnumerator bumper_car_cr(On.ClownLevelClown.orig_bumper_car_cr orig, ClownLevelClown self)
        {
            self.notDashing = true;
            bool isFlipped = self.transform.position.x < PlayerManager.GetPlayer(PlayerId.PlayerOne).transform.position.x;
            Vector3 bumperPos = self.transform.position;
            //float offsetDash = 150f;
            //float offsetMove = 250f;
            LevelProperties.Clown.BumperCar p = self.properties.CurrentState.bumperCar;
            //string[] movementPattern = p.movementStrings.GetRandom<string>().Split(new char[]
            //{
            //','
            //});
            //string[] dashDelayPattern = p.attackDelayString.GetRandom<string>().Split(new char[]
            //{
            //','
            //});
            float t = 0f;
            float speed = p.movementSpeed;
            //int movementIndex = UnityEngine.Random.Range(0, movementPattern.Length);
            //self.timerIndex = UnityEngine.Random.Range(0, dashDelayPattern.Length);
            //self.StartCoroutine(self.dash_timer_cr(dashDelayPattern));
            self.emitAudioFromObject.Add("clown_bumper_move");
            self.emitAudioFromObject.Add("clown_dash_start");
            self.emitAudioFromObject.Add("clown_dash_end");
            for (; ; )
            {
                //if (self.notDashing)
                //{
                    //if (movementPattern[movementIndex][0] == 'F')
                    //{
                    //    self.animator.SetTrigger("Move");
                    //    while (t < p.movementDuration && self.notDashing && !self.stop)
                    //    {
                    //        speed = ((!isFlipped) ? (-p.movementSpeed) : p.movementSpeed);
                    //        self.transform.AddPosition(speed * CupheadTime.Delta, 0f, 0f);
                    //        t += CupheadTime.Delta;
                    //        yield return null;
                    //    }
                    //    AudioManager.Play("clown_bumper_move");
                    //    if (self.notDashing)
                    //    {
                    //        yield return CupheadTime.WaitForSeconds(self, p.movementDelay);
                    //    }
                    //}
                    //else if (movementPattern[movementIndex][0] == 'B')
                    //{
                    //    self.animator.SetTrigger("Move");
                    //    while (t < p.movementDuration && self.notDashing && !self.stop)
                    //    {
                    //        speed = ((!isFlipped) ? p.movementSpeed : (-p.movementSpeed));
                    //        if (self.transform.position.x >= (float)Level.Current.Left + offsetDash && self.transform.position.x <= (float)Level.Current.Right - offsetDash)
                    //        {
                    //            self.transform.AddPosition(speed * CupheadTime.Delta, 0f, 0f);
                    //            t += CupheadTime.Delta;
                    //            yield return null;
                    //        }
                    //        yield return null;
                    //    }
                    //    AudioManager.Play("clown_bumper_move");
                    //    if (self.notDashing)
                    //    {
                    //        yield return CupheadTime.WaitForSeconds(self, p.movementDelay);
                    //    }
                    //}
                //    self.stop = false;
                //    t = 0f;
                //    movementIndex = (movementIndex + 1) % movementPattern.Length;
                //    yield return null;
                //}
                //else
                //{
                    //float dist = 640f - self.transform.position.x;
                    //if (dist < 50f)
                    //{
                    //    self.animator.Play("Move_Forward");
                    //    while (t < p.movementDuration)
                    //    {
                    //        speed = ((!isFlipped) ? (-p.movementSpeed) : p.movementSpeed);
                    //        self.transform.AddPosition(speed * CupheadTime.Delta, 0f, 0f);
                    //        t += CupheadTime.Delta;
                    //        yield return null;
                    //    }
                    //}
                    AudioManager.Play("clown_dash_start");
                    self.animator.Play("Dash_Start");
                    yield return CupheadTime.WaitForSeconds(self, p.bumperDashWarning);
                    self.animator.SetTrigger("Continue");
                    float endPos = isFlipped ? 1000 : -1000;
                    while (self.transform.position.x != endPos)
                    {
                        bumperPos.x = Mathf.MoveTowards(self.transform.position.x, endPos, p.dashSpeed / 2 * CupheadTime.Delta * self.hitPauseCoefficient());
                        self.transform.position = bumperPos;
                        yield return null;
                    }
                    GameObject.Destroy(self.gameObject);
                    AudioManager.Play("clown_dash_end");
                    //self.animator.SetTrigger("End");
                    //isFlipped = !isFlipped;
                    //yield return self.animator.WaitForAnimationToEnd(self, "Dash_End", false, true);
                    //self.notDashing = true;
                    //t = 0f;
                    //self.StartCoroutine(self.dash_timer_cr(dashDelayPattern));
                //}
                //yield return null;
            }
            //yield break;
        }


        void StartBumperCar(On.ClownLevelClown.orig_StartBumperCar orig, ClownLevelClown self)
        {
            self.state = ClownLevelClown.State.BumperCar;
            self.animator.SetBool("BumperDeath", false);
            self.StartCoroutine(self.bumper_car_cr());
        }
        IEnumerator intro_cr(On.ClownLevelClown.orig_intro_cr orig, ClownLevelClown self)
        {
            yield return CupheadTime.WaitForSeconds(self, 2f);
            self.animator.SetTrigger("Continue");
            yield return self.animator.WaitForAnimationToEnd(self, "Intro_End", false, true);
            self.StartBumperCar();
            yield break;
        
        }
        IEnumerator x_cr(On.TrainLevelBlindSpecterEyeProjectile.orig_x_cr orig, TrainLevelBlindSpecterEyeProjectile self)
        {
            float t = 0;
            while (t < self.time.x)
            {
                t += CupheadTime.FixedDelta;
                yield return null;
                
            }
        }

        private void PlayAnnouncerReady(On.Level.orig_PlayAnnouncerReady orig, Level self)
        {
                AudioManager.Play("level_announcer_ready");
        }

        public void Level_Awake(On.Level.orig_Awake orig, Level self)
        {
            orig(self);
            GameObject flower = null;
            foreach (UnityEngine.Object obj in MultiLoader.Instance.loadedAssets[bundlePath].asset)
            {
                Plugin.Log("Checking asset: " + obj.name);
                Plugin.Log("Type of asset: " + obj.GetType());
                GameObject gameobject = obj as GameObject;
                if (gameobject != null)
                {
                    foreach (UnityEngine.Object unityobject in gameobject.GetComponentsInChildren<UnityEngine.Object>())
                    {
                        Plugin.Log("    Child: " + unityobject.name + "; Type: " + unityobject.GetType());
                    }
                }

                flower = GameObject.Instantiate(gameobject);
            }

            flower.name = "flower";
            SpriteRenderer spriteRenderer = flower.GetComponent<SpriteRenderer>();
            Shader errorShader = Shader.Find("Hidden/InternalErrorShader");
            Shader defaultShader = Shader.Find("Sprites/Default");
            if (spriteRenderer != null && spriteRenderer.material.shader == errorShader)
            {
                spriteRenderer.material = new Material(defaultShader);
            }
            flower.GetComponent<AnimationHelper>().speed = 1;
            flower.GetComponent<Animator>().speed = 0.2f;
            flower.GetComponent<BoxCollider2D>().gameObject.layer = 0;
            flower.GetComponent<BoxCollider2D>().isTrigger = false;
            flower.GetComponent<HitFlash>().self = new HitFlash.RendererProperties(flower.GetComponent<SpriteRenderer>());
            flower.AddComponent<FlowerClass>();

            flower.GetComponent<SpriteRenderer>().sortingLayerName = "Player";
            flower.GetComponent<SpriteRenderer>().sortingOrder = 101;

            flower.transform.SetPosition(350, 600);

            foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>())
            { 
                if (obj.name.Contains("URN"))
                {
                    GameObject.Destroy(obj);
                }
            }
        }
        
        public static class Savestate
        {
            public static Transform bossTransform;
            public static int index;
            public static char pattern;
        }
    }
}
