using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playermesen : MonoBehaviour
{
    public float mouseSensitivity = 500.0f;//�}�E�X�������Ƃ��̃J�����ւ̔����̑���
    public Transform playerBody;
    private float xRotation = 0.0f;

    

    void Update()
    {
        if (playerBody == null) return; // ← 追加！
        // �}�E�X��X����Y���̓������擾
        //mouseSensitivity�̓}�E�X�̊��x�𒲐�
        //Time.deltaTime�͑O�̃t���[������̌o�ߎ���
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // �㉺�̎��_�ړ��̐���
        //xRotation�̓J�����̏㉺�̉�]�p�x���L�^
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // �J�����̏㉺�̉�]��K�p
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // �L���[�u�̍��E�̉�]��K�p
        playerBody.Rotate(Vector3.up * mouseX);
    }
    void Start()
    {
        // �J�����̉�]���Q�[���J�n���Ƀ��Z�b�g
        xRotation = 0.0f;
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
   
        // �J�����̉�]���Q�[���J�n���Ƀ��Z�b�g
        xRotation = 0.0f;
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}