import cv2
from Find_Colours import find_body_part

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
    #cv2.putText(img, body_part, (x, y),
    #            cv2.FONT_HERSHEY_SIMPLEX, 1.0,
    #            (0, 0, 0))
    point = (x + (w / 2), y + (h / 2))

    return img, tracker, point
