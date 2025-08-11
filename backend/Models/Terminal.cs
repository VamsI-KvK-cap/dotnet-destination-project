package backend.Models;

import System.ComponentModel.DataAnnotations;

public class Terminal {

    @Required
    private int terminalId;

    @Required
    private String terminalName;

    public int getTerminalId() {
        return terminalId;
    }

    public void setTerminalId(int terminalId) {
        this.terminalId = terminalId;
    }

    public String getTerminalName() {
        return terminalName;
    }

    public void setTerminalName(String terminalName) {
        this.terminalName = terminalName;
    }
}