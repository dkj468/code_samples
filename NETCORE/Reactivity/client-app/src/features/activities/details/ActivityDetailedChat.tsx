import { observer } from "mobx-react-lite";
import { useEffect } from "react";
import * as Yup from "yup";

import {
  Segment,
  Header,
  Comment,
  Form,
  Button,
  Loader,
} from "semantic-ui-react";
import { useStore } from "../../../app/stores/store";
import { Activity } from "../../../app/models/activity";
import { Link } from "react-router-dom";
import { Field, FieldProps, Formik } from "formik";
import MyTextAreaInput from "../../../app/common/form/MyTextArea";
import { formatDistanceToNow } from "date-fns";

interface Props {
  activity: Activity;
}
export default observer(function ActivityDetailedChat({ activity }: Props) {
  const { commentStore } = useStore();

  useEffect(() => {
    if (activity) {
      commentStore.makeSignalRConnection(activity.id);
    }

    // useEffect clean up function
    return () => {
      commentStore.stopSignalRConnection();
    };
  }, [commentStore, activity]);
  return (
    <>
      <Segment
        textAlign="center"
        attached="top"
        inverted
        color="teal"
        style={{ border: "none" }}
      >
        <Header>Chat about this event</Header>
      </Segment>
      <Segment attached clearing>
        <Comment.Group>
          {commentStore.comments &&
            commentStore.comments?.map((comment) => (
              <Comment key={comment.id}>
                <Comment.Avatar src={comment.image || "/assets/user.png"} />
                <Comment.Content>
                  <Comment.Author
                    as={Link}
                    to={`/profiles/${comment.username}`}
                  >
                    {comment.displayName}
                  </Comment.Author>
                  <Comment.Metadata>
                    <div>{formatDistanceToNow(comment.createdAt)} ago</div>
                  </Comment.Metadata>
                  <Comment.Text>{comment.body}</Comment.Text>
                  <Comment.Actions>
                    <Comment.Action>Reply</Comment.Action>
                  </Comment.Actions>
                </Comment.Content>
              </Comment>
            ))}
        </Comment.Group>
        <Formik
          enableReinitialize
          initialValues={{ body: "" }}
          validationSchema={Yup.object({
            body: Yup.string().required("comment text is required"),
          })}
          onSubmit={(values, { resetForm }) =>
            commentStore
              .sendComment(values.body, activity.id)
              .then(() => resetForm())
          }
        >
          {({ handleSubmit, isSubmitting, dirty, isValid }) => (
            <Form className="ui form">
              <Field name="body">
                {(props: FieldProps) => (
                  <div style={{ position: "relative" }}>
                    <Loader active={isSubmitting} />
                    <textarea
                      placeholder="Enter your comment (Enter to submit, SHIFT + enter for new line)"
                      rows={2}
                      {...props.field}
                      onKeyPress={(e) => {
                        if (e.key === "Enter" && e.shiftKey) {
                          return;
                        }
                        if (e.key === "Enter" && !e.shiftKey) {
                          e.preventDefault();
                          isValid && handleSubmit();
                        }
                      }}
                    />
                  </div>
                )}
              </Field>
            </Form>
          )}
        </Formik>
      </Segment>
    </>
  );
});
