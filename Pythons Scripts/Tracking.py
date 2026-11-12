import cv2
from Find_Colours import find_body_part
from BodyParts import BodyPart


def calibrate(img, body_part):
    bounding_box = find_body_part(img, body_part)
    print(bounding_box)
    return bounding_box

def initialize_tracker(img, bounding_box):
    tracker = cv2.TrackerKCF().create()
    tracker.init(img, bounding_box)
    return tracker

def update_tracker(img, tracker, body_part):
    success, bounding_box = tracker.update(img)
    if not success:
        bounding_box = calibrate(img, body_part)
        if bounding_box is None:
            return img, None, bounding_box
        else:
            tracker = initialize_tracker(img, bounding_box)
    x,y,w,h = bounding_box
    img = cv2.rectangle(img, (x, y),
                        (x + w, y + h),
                        (0, 0, 0), 2)
    cv2.putText(img, body_part, (x, y),
                cv2.FONT_HERSHEY_SIMPLEX, 1.0,
                (0, 0, 255))
    point = (x + (w / 2), y + (h / 2))

    return img, tracker, point


"""
def update_all_trackers(img, trackers):
    body_parts = [BodyPart.Ankle.name, BodyPart.Knee.name, BodyPart.Hip.name, BodyPart.Shoulder.name]
    location_points = [0,0,0,0]
    tracker_list = []
    for tracker in trackers:
        tracker_list.append(tracker)

    for i in range(4):
        img, tracker_list[i], location_points[i] = update_tracker(img, trackers[i], body_parts[i])

    return img, trackers, location_points
"""
"""The Emma Method!
vid = cv2.VideoCapture(0)

a, b = vid.read()
bb = cv2.selectROI("Frame", b)
bb2 = cv2.selectROI("Frame", b)

shoulder_tracker = cv2.TrackerKCF.create()
shoulder_tracker.init(b, bb)

knee_tracker = cv2.TrackerKCF().create()
knee_tracker.init(b, bb2)


video = cv2.VideoCapture(0)
while True:
    ret, frame = video.read()

    if not ret:
        break


    success, bb = shoulder_tracker.update(frame)
    #print(bb)
    x,y,w,h = bb
    frame = cv2.rectangle(frame, (x, y),
                        (x + w, y + h),
                        (0, 0, 0), 2)

    success2, bb2 = knee_tracker.update(frame)
    print(success2, bb2)
    x2,y2,w2,h2 = bb2
    frame = cv2.rectangle(frame, (x2, y2),
                        (x2 + w2, y2 + h2),
                        (0, 0, 0), 2)
    cv2.imshow('frame', frame)

    if cv2.waitKey(1) & 0xFF == ord('q'):
        break


vid.release()
cv2.destroyAllWindows()
"""