using System;
using System.Collections.Generic;
using BasicCore.BasicDebug;
using BasicCore.BasicTools.DataCenter;
using BasicCore.BasicTools.SoundDropDown;
using BasicCore.Helpers;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using EconomyFlow;
//using GameSystems.RagDollSystem;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace GameSystems.SlingShot
{
    // [RequireComponent(typeof(Rigidbody))]
    // public class Projectile : MonoBehaviour
    // {
    //     public UnityAction OnFinished;
    //     
    //     [Header("Launch")]
    //     [SerializeField] private float velocityAtLaunch = 50f;
    //     [SerializeField] private float sensitivity = 3f;
    //     [SerializeField] private float airTimeSensitivity = 1.3f;
    //     [SerializeField]private bool finished;
    //     [SerializeField]private Rigidbody myRigid;
    //     private bool isLaunched;
    //     [TrackValue][SerializeField] private bool grounded;
    //     [SerializeField] private float groundCheckDistance;
    //     [SerializeField] private LayerMask groundLayer;
    //     [SerializeField] private EconomyMap economyMap;
    //     private float yTurnValue;
    //     private float launchDistance = 10;
    //     [SerializeField] private float minIsMovingSpeed = 5f;
    //     [SerializeField] private Transform modelRotation;
    //     [SerializeField] private Vector2 minMaxRotation;
    //     [SerializeField] private float rotationSensitivity = 0.5f;
    //     [FormerlySerializedAs("snappingDump")] [SerializeField] private float rightAxisLerpSpeed = 1.03f;
    //     [SerializeField] private float maxLerpForceAtGroundCheckDistance;
    //     private Vector3 oldPosition;
    //     private Vector3 startPoint;
    //     [SerializeField] private float currentSpeed;
    //     public float Speed => currentSpeed;
    //     public bool IsLaunched => isLaunched;
    //     [SerializeField] private float launchCounter;
    //     [SerializeField] private Vector3 LaunchDirection;
    //     public void GO(float pullCapacity, Vector3 launchDirection)
    //     {
    //         
    //         if (isLaunched) return;
    //         LaunchDirection = launchDirection;
    //         launchCounter = 3f;
    //         startPoint = transform.position;
    //         
    //         float maxVelocity = economyMap.GetValueForDataValue(DataValueTypes.Slingshot);
    //         
    //         velocityAtLaunch = BTools.RemapValues(0.2f, 1f, 20f, maxVelocity, Mathf.Clamp(pullCapacity, 0.2f, 1f));
    //         
    //         myRigid.AddForce(transform.forward * velocityAtLaunch, ForceMode.VelocityChange);
    //         
    //         InputReader.OnMove += HandleTurning;
    //         isLaunched = true;
    //     }
    //     private int trajectorySamples = 10;
    //     private float trajectoryTimeWindow = 0.5f;
    //
    //     private Queue<Vector3> trajectoryPoints = new Queue<Vector3>();
    //     private Queue<float> trajectoryTimes = new Queue<float>();
    //     float turnLerp = 0.1f;
    //     private Vector3 averagedTrajectoryDir;
    //     private void TrackTrajectory()
    //     {
    //         // Ignore near-zero motion to prevent noise
    //         
    //         Vector3 currentPos = myRigid.position;
    //         float currentTime = Time.time;
    //
    //         if(trajectoryPoints != null && trajectoryTimes != null){}
    //         else
    //         {
    //             return;
    //         }
    //         trajectoryPoints.Enqueue(currentPos);
    //         trajectoryTimes.Enqueue(currentTime);
    //
    //         // ✅ Enforce TIME window (0.5 seconds)
    //         while (trajectoryTimes.Count > 0 &&
    //                currentTime - trajectoryTimes.Peek() > trajectoryTimeWindow)
    //         {
    //             trajectoryPoints.Dequeue();
    //             trajectoryTimes.Dequeue();
    //         }
    //
    //         // ✅ Enforce SIZE limit (safety clamp)
    //         while (trajectoryPoints.Count > trajectorySamples)
    //         {
    //             trajectoryPoints.Dequeue();
    //             trajectoryTimes.Dequeue();
    //         }
    //
    //         // ✅ Build averaged direction
    //         if (trajectoryPoints.Count >= 2)
    //         {
    //             Vector3 sum = Vector3.zero;
    //             Vector3[] points = trajectoryPoints.ToArray();
    //
    //             for (int i = 1; i < points.Length; i++)
    //             {
    //                 Vector3 delta = points[i] - points[i - 1];
    //
    //                 if (delta.sqrMagnitude > 0.0001f)
    //                     sum += delta.normalized;
    //             }
    //
    //             if (sum.sqrMagnitude > 0.0001f)
    //                 averagedTrajectoryDir = sum.normalized;
    //         }
    //     }
    //
    //     private bool playedBump = false;
    //     private void LateUpdate()
    //     {
    //         if (isLaunched && IsMoving() && !finished)
    //         {
    //             TrackTrajectory();
    //             LerpingStuff();
    //             if (!playedBump && goundDistance < 9)
    //             {
    //                 if (Sounder.sound != null)
    //                 {
    //                     Sounder.sound.Play("Bump");
    //                 }
    //
    //                 playedBump = true;
    //             }
    //
    //             if (goundDistance > 9)
    //             {
    //                 playedBump = false;
    //             }
    //         }
    //
    //        
    //     }
    //
    //     private void OnDisable()
    //     {
    //         InputReader.OnMove -= HandleTurning;
    //     }
    //
    //     private bool imputOn = false;
    //
    //     
    //     private void HandleTurning(InputHelper.FingerData f)
    //     {
    //         if (!isLaunched) return;
    //         // if (ragdollmanager.IsUsingGravity)
    //         // {
    //         //     return;
    //         // }
    //         float calculatedSens = sensitivity;
    //         if (!grounded)
    //         {
    //             calculatedSens = airTimeSensitivity;
    //         }
    //         // 1. Horizontal swipe = left/right steering value
    //         float steer = f.delta.x * calculatedSens;
    //
    //         // 2. Current velocity info
    //         Vector3 vel = myRigid.velocity;
    //         if (vel.sqrMagnitude < 0.01f) return;
    //
    //         float speed = vel.magnitude;
    //
    //         // 3. Determine current forward and right
    //         Vector3 forward = vel.normalized;
    //         Vector3 right = transform.right;
    //
    //         // 4. Compute desired new direction
    //         Vector3 steeredDir = (forward + right * (steer * Time.deltaTime)).normalized;
    //
    //         // ============================
    //         // ✅ HARD 45° GLOBAL CLAMP
    //         // ============================
    //         float maxAngle = 45f;
    //         float angle = Vector3.Angle(Vector3.forward, steeredDir);
    //
    //         if (angle > maxAngle)
    //         {
    //             steeredDir = Vector3.RotateTowards(
    //                 Vector3.forward,
    //                 steeredDir,
    //                 Mathf.Deg2Rad * maxAngle,
    //                 0f
    //             );
    //         }
    //         // 5. Gradually bend velocity toward this direction
    //         turnLerp = 0.1f;            
    //         Vector3 newVel = Vector3.Lerp(vel, steeredDir * speed, turnLerp);
    //         imputOn = true;
    //         myRigid.velocity = newVel;
    //         inputOnCounter = 0.1f;
    //     }
    //
    //     private float inputOnCounter = 0f;
    //     [SerializeField] private float goundDistance;
    //     
    //     private bool GroundChecker()
    //     {
    //
    //         if (Physics.SphereCast(transform.position, 0.6f, Vector3.down,out RaycastHit hitINfo, Mathf.Infinity, groundLayer))
    //         {
    //             goundDistance = transform.position.y - hitINfo.point.y;
    //             if (goundDistance >= groundCheckDistance)
    //             {
    //                 grounded = false;
    //             }
    //             else
    //             {
    //                 grounded = true;    
    //             }
    //         }
    //         else
    //         {
    //             grounded = false;
    //         }
    //         return grounded;
    //     }
    //
    //     //[SerializeField] private float topAxisLerpSpeed;
    //     private Vector3 upDIrectionLerp;
    //     
    //     private void LerpingStuff()
    //     {
    //         // float usableSnapDump = rightAxisLerpSpeed;
    //         // float usableTopAxisLerp = topAxisLerpSpeed;
    //         float lerpRemapped = BTools.RemapValues(6.01f, groundCheckDistance, rightAxisLerpSpeed, maxLerpForceAtGroundCheckDistance, Mathf.Clamp(goundDistance, 7.5f, groundCheckDistance));
    //         
    //         upDIrectionLerp = Vector3.Lerp(transform.up, Vector3.up, lerpRemapped * Time.deltaTime);
    //         Vector3 velocity = myRigid.velocity.normalized;
    //         if (myRigid.velocity.magnitude < 5f)
    //         {
    //             velocity = LaunchDirection;
    //         }
    //         Vector3 targetRight = Vector3.Cross(upDIrectionLerp, velocity).normalized;
    //         transform.right = Vector3.Lerp(transform.right, targetRight, lerpRemapped * Time.deltaTime);
    //         
    //
    //     }
    //     private void FixedUpdate()
    //     {
    //         if (finished) return;
    //         if (!isLaunched) return;
    //         
    //         inputOnCounter -= Time.fixedDeltaTime;
    //         if (inputOnCounter <= 0f)
    //         {
    //             imputOn = false;
    //         }
    //         
    //         ApplyDirectionalRotationPerSpeed();
    //         Debug.DrawRay(transform.position, myRigid.velocity, Color.black, 1f);
    //         if (GroundChecker())
    //         {
    //             //HandleSlowDown();
    //         }
    //
    //         launchDistance = Vector3.Distance(startPoint, transform.position);
    //         if (!IsMoving() && !finished && launchDistance > 10)
    //         {
    //             finished = true;
    //             myRigid.velocity = Vector3.zero;
    //             // if (!ragdollmanager.IsLaunched)
    //             // {
    //             //     ragdollmanager.Launch(myRigid.velocity * 10f);
    //             // }
    //             myRigid.AddForce(transform.right * 80f, ForceMode.Impulse);
    //             OnFinished?.Invoke();
    //         }
    //
    //         currentSpeed = myRigid.velocity.magnitude;
    //     }
    //
    //   
    //      private float launchDotThreshold = -0.7f;
    //      private float maxExpectedCrashForce = 800f; // tune in inspector
    //      private float minLaunchSpeed = 6f;
    //     float strongestOpposingDot = 1f;
    //      private float impulseForce;
    //     private void OnCollisionEnter(Collision collision)
    //     {
    //         if (!isLaunched) return;
    //         
    //         Vector3 vDir = averagedTrajectoryDir.sqrMagnitude > 0.01f
    //             ? averagedTrajectoryDir
    //             : myRigid.velocity.normalized;
    //
    //         float speed = myRigid.velocity.magnitude;
    //
    //         if (speed < 0.1f)
    //             return;
    //        
    //        
    //         
    //         // if (collision.transform.TryGetComponent(out HitReactor hr))
    //         // {
    //         //     hr.HitReactionHandler();
    //         // }
    //         //
    //         // ✅ 1. Find the MOST opposing contact normal
    //         strongestOpposingDot = 1f;
    //         ContactPoint strongestContact = collision.contacts[0];
    //
    //         foreach (var contact in collision.contacts)
    //         {
    //             float dot = Vector3.Dot(vDir, contact.normal);
    //
    //             if (dot < strongestOpposingDot)
    //             {
    //                 strongestOpposingDot = dot;
    //                 strongestContact = contact;
    //             }
    //         }
    //
    //         Vector3 toPointDirection = strongestContact.point - myRigid.position;
    //         float verticalDot = Vector3.Dot(toPointDirection.normalized, Vector3.down);
    //         if (verticalDot > 0.3f)
    //         {
    //             DDBDbug.LogMedium("Vertical hit returning");
    //             return;
    //         }
    //         // ✅ Debug visualization
    //         
    //
    //         // ✅ 2. True impact force from impulse
    //         impulseForce = collision.impulse.magnitude / Time.fixedDeltaTime;
    //
    //         // ✅ 3. NORMALIZED impact strength (0–1)
    //         float normalizedImpact =
    //             impulseForce / (myRigid.mass * maxExpectedCrashForce);
    //
    //         normalizedImpact = Mathf.Clamp01(normalizedImpact);
    //
    //         // ✅ 4. FINAL LAUNCH CONDITION
    //         bool directionValid = strongestOpposingDot <= launchDotThreshold;
    //         bool forceValid = normalizedImpact > 0.5f;   // tune
    //         bool speedValid = speed > minLaunchSpeed;
    //
    //         if (directionValid && forceValid && speedValid && launchDistance > 15f)
    //         {
    //             
    //            // ragdollmanager.Launch(myRigid.velocity.WithAddY(15));
    //         }
    //         
    //         // ✅ Debug values
    //         DDBDbug.LogMedium(
    //             $"Dot: {strongestOpposingDot:F2} | ImpactNorm: {normalizedImpact:F2} | Speed: {speed:F2}"
    //         );
    //     }
    //
    //
    //     private float bodyCounter = 3f;
    //     private bool IsMoving()
    //     {
    //         if (launchCounter > 0)
    //         {
    //             launchCounter -= Time.deltaTime;
    //             return true;
    //         }
    //         if (oldPosition.z > transform.position.z)
    //         {
    //             return false;
    //         }
    //
    //         oldPosition.z = transform.position.z;
    //         // if (!ragdollmanager.IsLaunched)
    //         // {
    //         //     return myRigid.velocity.magnitude > minIsMovingSpeed;
    //         // }
    //         // if (ragdollmanager.IsUsingGravity)
    //         // {
    //         //     return false;
    //         // }
    //         // if (bodyCounter > 0)
    //         // {
    //         //     bodyCounter -= Time.deltaTime;
    //         //     return true;
    //         // }
    //         return true;
    //     }
    //     
    //   
    //    
    //
    //     private float angle = 0f;
    //     private void ApplyDirectionalRotationPerSpeed()
    //     {
    //         angle -= BTools.RemapValues(
    //             minIsMovingSpeed,
    //             90,
    //             minMaxRotation.x,
    //             minMaxRotation.y,
    //             myRigid.velocity.magnitude
    //         ) * rotationSensitivity;
    //
    //         // Wrap angle to avoid float overflow, optional but good practice
    //         if (angle > 360f) angle -= 360f;
    //         if (angle < 0f) angle += 360f;
    //
    //         modelRotation.localRotation = Quaternion.Euler(angle, 180, 0);
    //     }
    //
    //   
    //
    //     
    //     public void Reset()
    //     {
    //         myRigid.velocity = Vector3.zero;
    //         myRigid.angularVelocity = Vector3.zero;
    //
    //         isLaunched = false;
    //         finished = false;
    //         InputReader.OnMove -= HandleTurning;
    //     }
    // }
}
