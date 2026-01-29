// wwwroot/formSubmit.js
window.googleFormSubmit = (url, payloadJson) => {
    
    const payload = JSON.parse(payloadJson);
    const formData = new FormData();
    
    // Convert JSON payload to FormData (key1=value1&key2=value2 format)
    for (const key in payload) {
        if (payload.hasOwnProperty(key)) {
            // Append the key/value exactly as received from C#
            formData.append(key, payload[key]);
        }
    }

    // Use Fetch API to send the request as multipart/form-data
    return fetch(url, {
        method: 'POST',
        // DO NOT set Content-Type header; Fetch handles it correctly for FormData.
        body: formData,
        mode: 'no-cors' // Crucial for external services
    })
    .then(response => {
        // Assume success if fetch completes without a network error
        return true; 
    })
    .catch(error => {
        console.error('Error sending data via JS Interop:', error);
        return false;
    });
};