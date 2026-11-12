import cv2
import Tracking
import Client

from Find_Colours import find_body_part
from Find_Colours import find_all_body_parts
from Find_Angles import find_angles
from BodyParts import BodyPart

def start():
    vid = cv2.VideoCapture(0)
    #client = Client.start_client()
    location_points = [None, None, None, None]
    trackers = [None, None, None, None]
    body_parts = [BodyPart.Ankle, BodyPart.Knee, BodyPart.Hip, BodyPart.Shoulder]
    while True:
        ret, frame = vid.read()
        if not ret:
            print("Video Ended")
            break

        for body_part in body_parts:
            if trackers[body_part.value] is None:
                bounding_box = find_body_part(frame, body_part.name)
                if bounding_box is not None:
                    trackers[body_part.value] = Tracking.initialize_tracker(frame, bounding_box)
            else:
                frame, trackers[body_part.value], location_points[body_part.value] = (
                    Tracking.update_tracker(frame, trackers[body_part.value], body_part.name))


        #img, trackers, location_points = Tracking.update_all_trackers(frame, trackers)
        #frame, points = find_all_body_parts(frame)

        print("Ankle Location: ", str(location_points[BodyPart.Ankle.value]) +
              " Hip Location: ", str(location_points[BodyPart.Hip.value]) +
              " Knee Location: ", str(location_points[BodyPart.Knee.value]) +
              " Shoulder ", str(location_points[BodyPart.Shoulder.value]))
        """
        knee_angle, hip_angle = find_angles(location_points)
        print("Knee Angle: ", knee_angle)
        print("Hip Angle: ", hip_angle)
        """
        #Client.send_data(client, points)

        cv2.imshow("Frame", frame)

        if cv2.waitKey(1) & 0xFF == ord('q'):
            #Client.stop_client(client)
            break

    vid.release()
    cv2.destroyAllWindows()

start()