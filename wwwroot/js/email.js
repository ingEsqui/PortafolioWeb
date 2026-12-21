window.emailService = {

    sendEmail: async function (name, email, subject, message) {

        const serviceId = "service_rt1gdto";
        const templateId = "template_f75kdi4";
        const publicKey = "ipagEp8sYYiTLaJqS";

        const templateParams = {
            name: name,
            email: email,
            subject: subject,
            message: message
        };

        const response = await fetch(
            "https://api.emailjs.com/api/v1.0/email/send",
            {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    service_id: serviceId,
                    template_id: templateId,
                    user_id: publicKey,
                    template_params: templateParams
                })
            }
        );

        if (!response.ok) {
            const error = await response.text();
            throw new Error(error || "No fue posible enviar el correo.");
        }

        return true;
    }
};