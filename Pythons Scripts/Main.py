import cv2
from enum import Enum
from Find_Colours import find_all_body_parts
from Find_Angles import find_angles
import Client

class BodyPart(Enum):
    Ankle = 0
    Hip = 1
    Knee = 2
    Shoulder = 3

def start():
    vid = cv2.VideoCapture(0)
    client = Client.start_client()
    while True:
        ret, frame = vid.read()
        if not ret:
            print("Video Ended")
            break

        frame, points = find_all_body_parts(frame)

        print("Ankle Location: ", str(points[BodyPart.Ankle.value]) +
              " Hip Location: ", str(points[BodyPart.Hip.value]) +
              " Knee Location: ", str(points[BodyPart.Knee.value]) +
              " Shoulder ", str(points[BodyPart.Shoulder.value]))

        knee_angle, hip_angle = find_angles(points)
        print("Knee Angle: ", knee_angle)
        print("Hip Angle: ", hip_angle)

        Client.send_data(client, points[BodyPart.Knee.value])

        cv2.imshow("Frame", frame)
        if cv2.waitKey(1) & 0xFF == ord('q'):
            Client.stop_client(client)
            break

    vid.release()
    cv2.destroyAllWindows()

start()