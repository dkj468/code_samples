import { ErrorMessage, Form, Formik } from "formik";
import MyTextInput from "../../../app/common/form/MyTextInput";
import { Button, Header, Label } from "semantic-ui-react";
import { useStore } from "../../../app/stores/store";
import { observer } from "mobx-react-lite";

const LoginForm = observer(() => {
  const store = useStore();
  const { login } = store.identityStore;

  return (
    <Formik
      enableReinitialize
      initialValues={{
        email: "",
        password: "",
        error: "",
      }}
      onSubmit={async (values, { setErrors, setSubmitting }) => {
        await login(values).catch(() => {
          setErrors({ error: "Invalid email or password" });
          setSubmitting(false);
        });
      }}
    >
      {(props) => {
        return (
          <Form
            className="ui form"
            onSubmit={props.handleSubmit}
            autoComplete="false"
          >
            <Header
              as="h2"
              content="Login to Reactivities"
              color="teal"
              textAlign="center"
            />
            <MyTextInput name="email" placeholder="Email" />
            <MyTextInput
              name="password"
              placeholder="Password"
              type="password"
            />

            <ErrorMessage
              name="error"
              render={() => (
                <Label
                  style={{ marginBottom: 10 }}
                  basic
                  color="red"
                  content={props.errors.error}
                />
              )}
            />
            <Button type="submit" positive fluid loading={props.isSubmitting}>
              Login
            </Button>
          </Form>
        );
      }}
    </Formik>
  );
});

export default LoginForm;
