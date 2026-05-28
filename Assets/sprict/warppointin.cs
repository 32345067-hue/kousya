using UnityEngine;
using UnityEngine.UI;  // UI��Text���g�����߂ɕK�v

public class warppointin : MonoBehaviour
{
    public Transform teleportDestination; // �e���|�[�g��̈ʒu���w�肷��I�u�W�F�N�g
    public GameObject player;            // �e���|�[�g����v���C���[�I�u�W�F�N�g
    public Text displayText;            // UI Text �R���|�[�l���g�ւ̎Q��
    private bool canTeleport = false;    // �e���|�[�g�\���ǂ����������t���O

    private void Start()
    {
        if (displayText != null)
        {
            displayText.gameObject.SetActive(false); // ������ԂŃe�L�X�g���\���ɂ���
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            canTeleport = true;
            if (displayText != null)
            {
                displayText.text ="4階へ行く";
                displayText.gameObject.SetActive(true); // �e�L�X�g��\������
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player)
        {
            canTeleport = false;
            if (displayText != null)
            {
                displayText.gameObject.SetActive(false); // �e�L�X�g���\���ɂ���
            }
        }
    }

   

    private void Update()
    {
        if (canTeleport && Input.GetKeyDown(KeyCode.Space))
        {
            if (teleportDestination != null && player != null)
            {
                // �e���|�[�g�����s
                player.transform.position = teleportDestination.position;

                // �v���C���[�̉�]��90�x�E�ɐݒ�
                // ���݂̉�]���擾���A90�x�E�ɉ�]������
                player.transform.rotation *= Quaternion.Euler(0, 90, 0);
            }
        }
    }

}
