using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Roulette : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _text;

    [SerializeField]
    private float _interval;
    private float _elapsted;

    [SerializeField]
    private int _min = 0;
    [SerializeField]
    private int _max = 2;

    private bool _isRunning;
    // Start is called before the first frame update
    void Start()
    {
        _text.text = "0";
        Run();
    }

    // Update is called once per frame
    void Update()
    {
        if (_isRunning)
        {
            _elapsted += Time.deltaTime;
            if (_elapsted >= _interval)
            {
                var v = Random.Range(_min, _max);
                _text.text = v.ToString();
                _elapsted = 0;
            }
        }
    }
    public void Run() 
    {
        _isRunning = true;
    }

    public void Stop() 
    {
        _isRunning = false;
    }
}
