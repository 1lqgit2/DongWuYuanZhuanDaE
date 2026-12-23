using UnityEngine;

namespace AMSDK.Utility {
    public class FpsHelper : MonoBehaviour {
        public static FpsHelper Instance { get; set; }

        private GUIStyle _styleButton = new GUIStyle();
        private Rect _rectBtn = new Rect();
        private int _fpsCount;
        private float _currentAvgFPS;
        private float _msec;
        private float _fps;
        private float _deltaTime;
        private string _text;
        private void Awake() {
            Instance = this;
            int w = Screen.width, h = Screen.height;
            setRectButton(w , h);
            ResetAvgFps();
        }
        private void Start() {
           
        }
        void Update() {
            _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
        }
        /// <summary>
        /// Show FPS in Screen
        /// </summary>
        private void OnGUI() {
            _msec = _deltaTime * 1000.0f;
            _fps = 1.0f / _deltaTime;
            UpdateCumulativeMovingAverageFPS(_fps);
            if (GUI.Button(_rectBtn , $" {_msec:00.0}ms {_fps:000}fps {_currentAvgFPS:000.0}Avg" , _styleButton)) {
                ResetAvgFps();
            }
        }
        /// <summary>
        /// Set Rect UI display FPS
        /// </summary>
        /// <param name="w">Width of Rech</param>
        /// <param name="h">Height of Rech</param>
        private void setRectButton(int w , int h) {
            _rectBtn.x = 0;
            _rectBtn.y = 0;
            _rectBtn.width = w / 2;
            _rectBtn.height = h * 2 / 80;
            _styleButton.alignment = TextAnchor.MiddleLeft;
            _styleButton.fontSize = h * 2 / 80;
            _styleButton.normal.textColor = Color.red;
        }
        /// <summary>
        /// Count AverageFps. Change color it by fps
        /// </summary>
        /// <param name="newFPS">Current game FPS</param>
        private void UpdateCumulativeMovingAverageFPS(float newFPS) {
            ++_fpsCount;
            _currentAvgFPS += (newFPS - _currentAvgFPS) / _fpsCount;
            _styleButton.normal.textColor = _currentAvgFPS > 55.0f ? Color.green : Color.red;
        }
        /// <summary>
        /// Reset Average FPS to current FPS. count again.
        /// </summary>
        private void ResetAvgFps() {
            _currentAvgFPS = 0;
            _fpsCount = 0;
        }
    }
}