using Rewired;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.Bindings;
using UnityEngine.Experimental.UIElements;

namespace FlowerBoss
{
    public class FlowerClass : AbstractLevelEntity
    {

        private DamageReceiver damageReceiver;

        private DamageDealer damageDealer;

        private State state;

        public FlowerProperties properties;


        private float SpeedY = 0;

        private bool facingLeft = true;




        public override void Awake()
        {
            base.Awake(); Plugin.Log(" 1 ");
            this.properties = new FlowerProperties(Level.Current.mode); Plugin.Log(" 2 ");
            this.damageDealer = DamageDealer.NewEnemy(); Plugin.Log(" 3 ");
            this.damageReceiver = this.GetComponent<DamageReceiver>(); Plugin.Log(" 4 ");
            this.damageReceiver.OnDamageTaken += this.OnDamageTaken; Plugin.Log(" 5 ");
            this.StartCoroutine(this.fall_cr()); Plugin.Log(" 7 ");
            StartCoroutine(this.Beppi_cr());
            //StartCoroutine(TemporaryInputChecker());
        }

        private void OnDamageTaken(DamageDealer.DamageInfo info)
        {
            this.properties.health -= info.damage;
            Level.Current.timeline.DealDamage(info.damage);
            
            if (this.properties.health < 0)
            {
                FlowerBoss.LoadPlayers.TheEarthisFlat.devilBomb.explosionPrefab.Create(transform.position, new Vector2(0.7f, 0.7f));
                Level.Current.StartCoroutine(die_cr(this));
            }
        }

        private static IEnumerator die_cr(FlowerClass flower)
        {
            flower.transform.AddPosition(0, 2000);
            flower.StopAllCoroutines();
            foreach (UnityEngine.Object obj in FindObjectsOfType<GameObject>())
            {
                if (obj.name == "Frogs_Tiger" || obj.name.Contains("FlyingMermaid_Fish_Homer_Bullet") || obj.name.Contains("Eye") || obj.name == "Clown" || obj.name.Contains("Triangle") || obj.name.Contains("UFO"))
                {
                    GameObject.Destroy(obj);
                }
            }
            yield return new WaitForSeconds(3f);
            Level.Current.zHack_OnWin();
        }

        private IEnumerator TemporaryInputChecker()
        {
            while (true)
            {
                foreach (Rewired.Controller.Button button in ReInput.controllers.GetControllers(ControllerType.Joystick)[0].Buttons)
                {
                    if (button.value)
                    {
                        Plugin.Log(button.name);
                    }
                    yield return null;
                }
            }
        }
        //
        //
        // BUTTON 6 IS SELECT
        public override void OnCollisionPlayer(GameObject hit, CollisionPhase phase)
        {
            base.OnCollisionPlayer(hit, phase);
            if (phase != CollisionPhase.Exit)
            {
                this.damageDealer.DealDamage(hit);
            }
        }


        public void Update()
        {
                if (this.damageDealer != null)
                {
                    this.damageDealer.Update();
                }   
        }

        private IEnumerator fall_cr()
        {

            //yield return this.animator.WaitForAnimationToStart(this, "Fall");
            while (this.transform.position.y >  this.properties.groundY + 100)
            {
                this.transform.AddPosition(0, -4);
                yield return new WaitForFixedUpdate();
            }

            this.animator.SetTrigger("Land");

            while (this.transform.position.y > this.properties.groundY + 50)
            {
                this.transform.AddPosition(0, -4);
                yield return new WaitForFixedUpdate();
            }
            
            StartCoroutine(pattern_loop());
        }

        private IEnumerator pattern_loop()
        {
            int index = UnityEngine.Random.Range(0, properties.currentPhase.Length-1);  
            while (true)
            {
                char pattern = 'B';
                HandlePhase();
                animator.speed = properties.Speed;
                index = (index + 1) % properties.currentPhase.Length;
                pattern = properties.currentPhase[index];

                yield return animator.WaitForAnimationToEnd(this);
                //PlayerManager.GetPlayer(PlayerId.PlayerOne).stats.HealthMax = 10;
                //PlayerManager.GetPlayer(PlayerId.PlayerOne).stats.Health = 10;
                for (int i = 0; i < properties.delay; i++)
                {
                    if ((!facingLeft && transform.position.x > 600) || (facingLeft && transform.position.x < -600))
                    {
                        animator.SetTrigger("Turn");

                        yield return animator.WaitForAnimationToEnd(this, "Turn", true);
                        facingLeft = !facingLeft;
                        transform.SetScale(-transform.localScale.x);
                        break;
                    }
                    transform.AddPosition(facingLeft ? -15 * properties.Speed : 15 * properties.Speed);
                    yield return new WaitForFixedUpdate();
                }
                transform.AddPosition(facingLeft ? -15 * properties.Speed : -15 * properties.Speed);

                if (pattern == 'E' || pattern == 'U' || pattern == 'B')
                {
                    if ((!facingLeft && transform.position.x > 100) || (facingLeft && transform.position.x < -160))
                    {
                        animator.SetTrigger("Turn");
                        yield return animator.WaitForAnimationToEnd(this, "Turn", true);
                        facingLeft = !facingLeft;
                        transform.SetScale(-transform.localScale.x);
                    }
                    animator.SetTrigger("Shoot");
                    yield return animator.WaitForAnimationToStart(this, "Shoot");
                   
                    Shoot(pattern);
                }
                if (pattern == 'J')
                {
                    animator.SetTrigger("Jump");
                    yield return animator.WaitForAnimationToStart(this, "Jump");
                    yield return new WaitForSeconds(3 / (24*properties.Speed));
                    float airFrames = 70 / (properties.Speed*properties.Speed);
                    for (SpeedY = 23 * properties.Speed; SpeedY > -23 * properties.Speed; SpeedY -= 46 / airFrames)
                    {
                        if (Mathf.Abs(transform.position.x) > 640)
                        {
                            facingLeft = !facingLeft;
                            transform.SetScale(-transform.localScale.x);
                        }
                        transform.AddPosition(facingLeft ? -15 * properties.Speed : 15 * properties.Speed, SpeedY);
                        yield return new WaitForFixedUpdate();
                    }
                }
                if (pattern == 'T' || pattern == 'P')
                {
                    GameObject platform = GameObject.Instantiate(LoadPlayers.TheEarthisFlat.ridgePlatform);
                    platform.GetComponent<SpriteRenderer>().sortingLayerName = "Player";
                    platform.GetComponent<SpriteRenderer>().sortingOrder = 100;
                    platform.transform.position = new Vector2(facingLeft ? -505 : 505, -700);
                    float airFrames = 70 / (properties.Speed*properties.Speed);
                    float deltaX = platform.transform.position.x + (facingLeft ? -260 : 260) - transform.position.x;
                    deltaX /= airFrames;
                    int i = 0;
                    animator.SetTrigger("Jump");
                    for (SpeedY = 15 * properties.Speed; SpeedY > -3; SpeedY -= 18f / airFrames)
                    {
                        i++;
                        if (Mathf.Abs(transform.position.x) > 640)
                        {
                            facingLeft = !facingLeft;
                            transform.SetScale(-transform.localScale.x);
                            deltaX = -deltaX;
                        }

                        if (platform.transform.position.y < -210)
                        {
                            platform.transform.AddPosition(0, 10 * properties.Speed);
                        }

                        transform.AddPosition(deltaX/properties.Speed, SpeedY);
                        Plugin.Log("Frame " + i + ": " + transform.position.y + " Speed: " + SpeedY);
                        yield return new WaitForFixedUpdate();
                    }
                    transform.SetPosition(null, 214);
                    if (pattern == 'T')
                    {
                        animator.SetTrigger("Shoot");
                        yield return animator.WaitForAnimationToEnd(this, "Jump");
                        yield return new WaitForFixedUpdate();
                        Shoot(pattern);
                        animator.SetTrigger("Shoot_Repeat");
                        yield return animator.WaitForAnimationToEnd(this, "Shoot");
                        for (int j = 0;  j < 15 / properties.Speed; j++)
                        {
                            yield return new WaitForFixedUpdate();
                        }
                        Shoot(pattern);
                        animator.SetTrigger("Shoot_Repeat");
                        for (int j = 0; j < 40 / properties.Speed; j++)
                        {
                            yield return new WaitForFixedUpdate();
                        }
                        Shoot(pattern);
                    }

                    if (pattern == 'P')
                    {
                        animator.SetTrigger("Shoot");
                        yield return animator.WaitForAnimationToEnd(this, "Jump");
                        yield return new WaitForFixedUpdate();
                        for (int j = 0; j < properties.trainEyeCount; j++)
                        {
                            animator.speed = 1.125f;
                            Shoot(pattern);
                            animator.SetTrigger("Shoot");
                            for (int f = 0; f < 20; f++)
                            {
                                yield return new WaitForFixedUpdate();
                            }
                        }
                        animator.speed = properties.Speed;
                    }

                    animator.SetTrigger("Jump");
                    yield return animator.WaitForAnimationToStart(this, "Jump");
                    yield return new WaitForSeconds(3 / (24 *properties.Speed));
                    SpeedY = 14f;
                    while (transform.position.y > this.properties.groundY + 50)
                    {
                        SpeedY -= 0.6f * properties.Speed * properties.Speed;
                        transform.AddPosition(facingLeft ? -15 * properties.Speed : 15 * properties.Speed, SpeedY);
                        yield return new WaitForFixedUpdate();
                    }
                    this.StartCoroutine(LowerPlat(platform));
                }
                
            }
        }
        private IEnumerator LowerPlat(GameObject platform)
        {
            while (platform.transform.position.y > -500)
            {
                platform.transform.AddPosition(0, -10 * properties.Speed);
                yield return new WaitForFixedUpdate();
            }
            GameObject.Destroy(platform);
        }
        private void Shoot(char attack)
        {
            Vector2 bulletRoot = new Vector2(transform.position.x + ((facingLeft) ? -40 : 40), transform.position.y + 40);
            if (attack == 'E')
            {
                FlyingMermaidLevelHomingProjectile eye = FlowerBoss.LoadPlayers.Properties.SpawnMermaidEye(bulletRoot);
                eye.StartCoroutine(eye_cr(eye));
            }
            if (attack == 'U')
            {
                FlyingBlimpLevelUFO ufo = null;
                if (Rand.Bool())
                {
                    ufo = FlowerBoss.LoadPlayers.Properties.SpawnUFO1(bulletRoot, facingLeft);
                }
                else
                {
                    ufo = FlowerBoss.LoadPlayers.Properties.SpawnUFO2(bulletRoot, facingLeft);
                }
                ufo.StopAllCoroutines();
                ufo.StartCoroutine(ufo.move_cr());
                ufo.StartCoroutine(ufo_cr(ufo));
            }
            if (attack == 'B')
            {
                FlowerBoss.LoadPlayers.Properties.SpawnBeeTriangle(Vector2.zero);//Parameter irrelevant
            }
            if(attack == 'T')
            {
                FrogsLevelTigerBullet tiger = FlowerBoss.LoadPlayers.Properties.SpawnTiger(bulletRoot);
                this.StartCoroutine(tiger_cr(tiger, facingLeft));
            }
            if (attack == 'P')
            {
                TrainLevelBlindSpecterEyeProjectile eye = FlowerBoss.LoadPlayers.Properties.SpawnEye(bulletRoot);
                this.StartCoroutine(eye_cr(eye, facingLeft));
            }
        }

        private IEnumerator eye_cr(TrainLevelBlindSpecterEyeProjectile eye, bool left)
        {
            while (Mathf.Abs(eye.transform.position.x) < 620)
            {
                eye.transform.AddPosition(left ? -5 : 5);
                yield return new WaitForFixedUpdate();
            }
            while (Mathf.Abs(eye.transform.position.x) < 1000)
            {
                eye.transform.AddPosition(left ? 5 : -5);
                yield return new WaitForFixedUpdate();
            }
            eye.End();
        }

        private IEnumerator tiger_cr(FrogsLevelTigerBullet tiger, bool left)
        {
            while (Mathf.Abs(tiger.transform.position.x) < 620)
            {
                tiger.transform.AddPosition(left ? -properties.bulletspeed: properties.bulletspeed);
                yield return new WaitForFixedUpdate();
            }
            if (Level.Current.mode == Level.Mode.Easy)
            {
                while (Mathf.Abs(tiger.transform.position.x) < 1000)
                {
                    tiger.transform.AddPosition(left ? -properties.bulletspeed : properties.bulletspeed);
                    yield return new WaitForFixedUpdate();
                }
            }
            else
            {
                while (Mathf.Abs(tiger.transform.position.x) < 1000)
                {
                    tiger.transform.AddPosition(left ? properties.bulletspeed : -properties.bulletspeed);
                    yield return new WaitForFixedUpdate();
                }
            }
            tiger.End();
        }

        private IEnumerator eye_cr(FlyingMermaidLevelHomingProjectile eye)
        {
            eye.transform.SetScale(0.2f, 0.2f);
            for (int i = 0; i < 16; i++)
            {
                eye.transform.localScale += new Vector3(0.05f, 0.05f);
                eye.transform.AddPosition(facingLeft ? -15 : 15);
                yield return new WaitForFixedUpdate();
            }
        }

        private IEnumerator ufo_cr(FlyingBlimpLevelUFO ufo)
        {
            ufo.transform.SetScale(0.2f, 0.2f);
            for (int i = 0; i < 16; i++)
            {
                ufo.transform.localScale += new Vector3(0.05f, 0.05f);
                ufo.transform.AddPosition(facingLeft ? -15 : 15);
                yield return new WaitForFixedUpdate();
            }

            while (ufo.transform.position.y < 1000)
            {
                ufo.transform.AddPosition(0, 3f);
                yield return new WaitForFixedUpdate();
            }
        }
        private IEnumerator Beppi_cr()
        {
            while (properties.health > 300)
            {
                yield return new WaitForFixedUpdate();
            }
            while (true)
            {
                FlowerBoss.LoadPlayers.Properties.SpawnBeppi(new Vector2(Rand.Bool() ? -1000 : 1000, PlayerManager.GetPlayer(PlayerId.PlayerOne).transform.position.y));
                yield return CupheadTime.WaitForSeconds(this, 5);
            }
        }
        public void HandlePhase()
        {
            if (Level.Current.mode == Level.Mode.Easy)
            {
                properties.bulletspeed = 6;
            }
            if (Level.Current.mode == Level.Mode.Normal)
            {
                properties.bulletspeed = 7f;
            }


            if (Level.Current.mode == Level.Mode.Easy)
            {
                properties.Speed = 0.7f;
                properties.trainEyeCount = 3;
                properties.delay = 35;
            }
            if (Level.Current.mode == Level.Mode.Normal)
            {
                properties.trainEyeCount = 6;
                properties.delay = 25;
            }
            if (Level.Current.mode == Level.Mode.Hard)
            {
                properties.delay = 20;
            }


            if (properties.health < 1300)
            {
                properties.currentPhase = properties.phaseTwo;

                if (Level.Current.mode == Level.Mode.Easy)
                {
                    properties.Speed = 0.85f;
                    properties.delay = 30;
                }
                if (Level.Current.mode == Level.Mode.Normal)
                {
                    properties.delay = 22;
                }
                if (Level.Current.mode == Level.Mode.Hard)
                {
                    properties.delay = 17;
                }
            }
            if (properties.health < 1100)
            {
                properties.currentPhase = properties.phaseThree;
                if (Level.Current.mode == Level.Mode.Easy)
                {
                    properties.Speed = 0.95f;
                    properties.delay = 25;
                }
                if (Level.Current.mode == Level.Mode.Normal)
                {
                    properties.delay = 20;
                    properties.Speed = 1.05f;
                }
                if (Level.Current.mode == Level.Mode.Hard)
                {
                    properties.delay = 15;
                    properties.Speed = 1.2f;
                }
            }
            if (properties.health < 700)
            {
                properties.currentPhase = properties.phaseFour;
                if (Level.Current.mode == Level.Mode.Easy)
                {
                    properties.delay = 21;
                    properties.Speed = 1.05f;
                }
                if (Level.Current.mode == Level.Mode.Normal)
                {
                    properties.delay = 18;
                    properties.Speed = 1.15f;
                }
                if (Level.Current.mode == Level.Mode.Hard)
                {
                    properties.delay = 10;
                    properties.Speed = 1.4f;
                }
            }
            if (properties.health < 450)
            {
                properties.currentPhase = properties.phaseFour;
                if (Level.Current.mode == Level.Mode.Easy)
                {
                    properties.delay = 20;
                }
                if (Level.Current.mode == Level.Mode.Normal)
                {
                    properties.delay = 14;
                    properties.bulletspeed = 9f;
                    properties.Speed = 1.3f;
                }
                if (Level.Current.mode == Level.Mode.Hard)
                {
                    properties.delay = 4;
                    properties.bulletspeed = 13.5f;
                    properties.Speed = 1.8f;
                }

            }
        }
        private enum State
        {
            Fall = 0,
            Land = 1,
            Run = 2,
            Shoot = 3,
            Shoot_Repeat = 4,
            Jump = 5,
            Turn = 6
        }
    }
}
